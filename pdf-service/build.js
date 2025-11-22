const { build, analyzeMetafile } = require('esbuild');
const { argv } = require('process');
const { resolve, isAbsolute, join: pathJoin, relative } = require('path');
const { mkdir, readdir, readFile, writeFile, chmod } = require('fs/promises');
const { existsSync } = require('fs');


const prod = argv[2] === '--prod',
    srcDir = __dirname,
    distFile = resolve(__dirname, 'dist/lambda.js');

/** @type {import('esbuild').Plugin} */
const nativePlugin = {
    name: 'native',
    setup(build){
        build.onResolve({ filter: /\.node$/ }, args => {
            if(args.namespace === 'native-stub'){
                return {
                    path: args.path,
                    namespace: 'native-binary',
                }
            }
            if(args.resolveDir === '') return; // Ignore unresolvable paths
            return {
                path: relative(__dirname, isAbsolute(args.path) ? args.path : pathJoin(args.resolveDir, args.path)),
                namespace: 'native-stub',
            }
        });
        build.onLoad({ filter: /.*/, namespace: 'native-stub' }, async args => ({
            contents: existsSync(args.path) ? `module.exports = require(require(${JSON.stringify(args.path)}));` : `throw new Error("Cannot require ${args.path}: file not found")`,
        }));
        build.onLoad({ filter: /.*/, namespace: 'native-binary' }, async args => ({
            contents: await readFile(args.path),
            loader: 'file',
        }));
    },
};

let phantomjsBinarySrc

const phantomjsPlugin = {
    name: 'phantomjs',
    setup(build){
        build.onResolve({ filter: /^(.*\/)?phantomjs(-prebuilt)?(\/.*)?$/ }, args => {
            if(args.namespace === 'phantomjs-stub'){
                return {
                    path: args.path,
                    namespace: 'phantomjs-binary',
                }
            }
            if(args.resolveDir === '') return; // Ignore unresolvable paths
            const phantomjsPath = require.resolve(args.path);
            const { location } = require(resolve(phantomjsPath, '..', 'location.js'));
            return {
                path: relative(__dirname, resolve(phantomjsPath, '..', location)),
                namespace: 'phantomjs-stub',
            }
        });
        build.onLoad({ filter: /.*/, namespace: 'phantomjs-stub' }, async args => ({
            contents: `exports.path = require("path").resolve(__dirname, require(${JSON.stringify(args.path)}));\n`
                + await readFile(resolve(__dirname, 'phantomjs-stub.js')),
            resolveDir: __dirname,
        }));
        build.onLoad({ filter: /.*/, namespace: 'phantomjs-binary' }, async args => {
            phantomjsBinarySrc = resolve(__dirname, args.path);
            return {
                contents: await readFile(phantomjsBinarySrc),
                loader: 'file',
            }
        });
    },
}

async function copyFileWithMeta(src, dist){
    const from = relative(__dirname, src);
    const data = await readFile(src);
    await writeFile(dist, data);
    return {
        inputs: {
            [from]: {
                bytes: data.length,
                imports: [],
            },
        },
        outputs: {
            [relative(__dirname, dist)]: {
                imports: [],
                exports: [],
                entryPoint: from,
                inputs: {
                    [from]: {
                        bytesInOutput: data.length,
                    },
                },
                bytes: data.length,
            },
        },
    };
}

async function copyTemplates(){
    const tplDir = resolve(srcDir, 'Templates');
    const tplDistDir = resolve(distFile, '..', relative(srcDir, tplDir));
    await mkdir(tplDistDir, { recursive: true });
    const processes = [];
    for(const file of await readdir(tplDir)){
        processes.push(copyFileWithMeta(resolve(tplDir, file), resolve(tplDistDir, file)));
    }
    return Promise.all(processes);
}

async function copyHtmlPdfScripts(){
    const scriptsDir = resolve(require.resolve('html-pdf/lib/index.js'), '..', 'scripts');
    const scriptsDistDir = resolve(distFile, '..', 'scripts');
    await mkdir(scriptsDistDir, { recursive: true });
    const processes = [];
    for(const file of await readdir(scriptsDir)){
        processes.push(copyFileWithMeta(resolve(scriptsDir, file), resolve(scriptsDistDir, file)));
    }
    return Promise.all(processes);
}

function mergeMetafiles(...metafiles){
    return {
        inputs: Object.assign(...metafiles.map(v => v.inputs)),
        outputs: Object.assign(...metafiles.map(v => v.outputs)),
    }
}

/** @type {import('esbuild').BuildOptions} */
const buildConfig = {
    entryPoints: [
        resolve(srcDir, 'lambda.ts'),
    ],
    bundle: true,
    outfile: distFile,
    sourcemap: false,
    allowOverwrite: true,
    minify: prod,
    minifyIdentifiers: prod,
    minifySyntax: prod,
    minifyWhitespace: prod,
    platform: 'node',
    format: 'cjs',
    tsconfig: 'tsconfig.json',
    metafile: true,
    plugins: [
        nativePlugin,
        phantomjsPlugin,
    ],
    legalComments: 'none',
};

function getPhantomjsBinaryName({ outputs }){
    for(const output in outputs){
        for(const input in outputs[output].inputs){
            if(input.startsWith('phantomjs-binary:')) return output;
        }
    }
}

void async function(){
    const [
        { metafile: baseMetafile },
        tplsMetafile,
        htmlpdfscriptsMetafile,
    ] = await Promise.all([ build(buildConfig), copyTemplates(), copyHtmlPdfScripts() ]);

    const metafile = mergeMetafiles(baseMetafile, ...tplsMetafile, ...htmlpdfscriptsMetafile);

    await chmod(resolve(__dirname, getPhantomjsBinaryName(metafile)), 0o755);

    if(prod) console.log(await analyzeMetafile(metafile));
}()
