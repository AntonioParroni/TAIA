import serverlessExpress from '@vendia/serverless-express';
import { app } from './server';

export const handler = serverlessExpress({
    app,
    binarySettings: {
        isBinary: () => true,
        contentTypes: ['application/*', 'application/pdf'],
    }
});