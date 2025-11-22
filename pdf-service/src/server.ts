import express, { Request, Response, Application }  from 'express';
import { ReadStream } from 'fs';
import { PdfGenerator } from './PdfGenerator';
import bodyParser from 'body-parser';

const app:Application = express();
const router = express.Router();

// app.use(express.json());
router.use(bodyParser.json());
router.use(bodyParser.urlencoded({ extended: true }));

router.get('/getHelloWorld', (req, res) => {     
    res.send('Hello World!');
});

router.post('/GetPDF', async (req:Request, res:Response):Promise<void> => {
    try{
        const pdfGenerator = new PdfGenerator();
        const stream : ReadStream =  await pdfGenerator.generatePdf(req.body.DocumentType, req.body);
        const chunk:Uint8Array[] = [];
        stream.on('data', (data : Uint8Array) => chunk.push(data)).on('end', () => {

            const buffer: Buffer = Buffer.concat(chunk);
            const bufferLength:number = buffer.length;

            res.setHeader('Content-Length', bufferLength);
            res.setHeader('Content-Type', 'application/pdf');
            res.setHeader('Content-Disposition', 'attachment');
            res.status(200);
            res.send(buffer);
            console.log('File sent');
        });
    }
    catch(exception){
        console.log(exception);
        res.statusMessage = (exception as Error).message;
        res.status(500);
        res.end();
    }
});

app.use('/', router);
// app.listen(3000, () => console.log('Server Listen!'))

export { app };
