# taia
Timesheet and Invoices application

## Technologies

Project is created with:

- Angular version 10
- ASP.NET version .NET 5.0
- Node.js version 14
- MySql database version 8.0.26

## Run all application components

To run ASP.NET with database and pdf-service in docker-compose:
```
docker-compose up --build
```

## Asp.Net

To build docker container for ASP.NET:
```
docker build -t taia.api
```
To run docker container for ASP.NET:
```
docker run taia.api
```

### Node.js 

To run Node.js for pdf-service:
Install Node.js locally on your PC with Node.js project version.

1. To run locally:
Open console in pdf-service folder and run commands:
```
npm install
npm runLocal
```

2. To build docker container for Node.js:
```
docker build -t pdf-service
```
To run docker container for Node.js:
```
docker run pdf-service
```

### MySql database

The database will be created automatically when ASP.NET project runs. Project will use Dapper ORM and execute SQL scripts in solution.
It may take a few minutes to create database.
