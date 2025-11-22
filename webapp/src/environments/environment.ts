/**
 * @license
 * Copyright Akveo. All Rights Reserved.
 * Licensed under the MIT License. See License.txt in the project root for license information.
 */
// The file contents for the current environment will overwrite these during build.
// The build system defaults to the dev environment which uses `environment.ts`, but if you do
// `ng build --env=prod` then `environment.prod.ts` will be used instead.
// The list of which env maps to which file can be found in `.angular-cli.json`.

export const environment = {
  production: false,
  //TaiaApiUrl: 'https://localhost:5001/api',
  TaiaApiUrl: 'https://xr6apyo1f4.execute-api.eu-central-1.amazonaws.com/Prod/api',
  CognitoUrl: 'https://taia-app.auth.eu-central-1.amazoncognito.com/',
  cognitoUserPoolId: 'eu-central-1_SWjNYEFUq',
  cognitoAppClientId: '5f94ielrv54d7iu8i1sqaqti9n',
  cognitoAppClientSecret: "3e7umpnpdi1n2sa40n5k39h5ha1rhb5l7k5i5grk8earvmsvqau"
};
