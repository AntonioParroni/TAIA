import ejs from 'ejs';
import fs, {ReadStream} from 'fs';
import * as path from 'path';
import utils from 'util';
import pdf from 'html-pdf';

export class PdfGenerator{

    private pathToTemplate:string = path.join(__dirname, 'Templates');

    public async generatePdf(pdfType: string, dataForPdf: unknown): Promise<ReadStream>{

        if(pdfType === 'Timesheet'){
            const stream: ReadStream = await this.createFile(path.join(this.pathToTemplate, 'TimesheetTemplate.ejs'), path.join(this.pathToTemplate, 'TimesheetStyle.css'), dataForPdf);
            return stream;
        }
        if(pdfType === 'Invoice'){
            const stream: ReadStream = await this.createFile(path.join(this.pathToTemplate, 'InvoiceTemplate.ejs'), path.join(this.pathToTemplate, 'InvoiceStyle.css'), dataForPdf);
            return stream;
        }
        else{
            throw 'Uncorrect documment type';
        }
    }


    private async createFile(pathToTemplate: string, pathToStyleSheet: string, dataForPdf: unknown): Promise<ReadStream> {

        try{

            const styles: string = await this.getFileInMemory(pathToStyleSheet);
            let imgSrc: string = 'file://' + __dirname + '/Templates/logo.png';
            imgSrc = path.normalize(imgSrc);
            const pdfPromise: Promise<ReadStream> = new Promise((resolve, reject) => {
                ejs.renderFile(pathToTemplate, { dataForPdf: dataForPdf, styles: styles, imgSrc: imgSrc}, async (err, data: string) => {
                    if (err) {
                        reject(err);
                    }
                    else {
                        // eslint-disable-next-line @typescript-eslint/no-explicit-any
                        const options: any = {
                            format: 'A4',
                            localUrlAccess: true
                        };
                        await pdf.create(data, options).toStream( function (err: Error, data: fs.ReadStream) {
                            if (err) {
                                reject(err);
                            }
                            else {
                                console.log('File created');
                                resolve(data);
                            }
                        });
                    }
                });
            });
            return pdfPromise;
        }
        catch(exception)
        {
            throw (exception as Error).message;
        }
    }

    private async getFileInMemory(pathToDocument: string): Promise<string> {
        console.log('Loading file in memory');
        try {
            const documentPath:string = path.resolve(pathToDocument);
            const readFile = utils.promisify(fs.readFile);
            return await readFile(documentPath, 'utf8');
        } 
        catch (err)
        {
            throw 'Can not load file';
        }
    }

}
