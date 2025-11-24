# Terminal Project

## Project Overview

This project consists of two main parts:

1. **Backend (.NET Worker + API)**  
   - Built with **.NET 8 Worker Service** and **ASP.NET Core API**.  
   - Functionality:
     - A background worker that writes the current date every minute to a file (`C:\DailyLogs.txt`).
     - REST API endpoints to interact with the application.  
   - Technology stack: C#, .NET 8, ASP.NET Core, ILogger.

2. **Frontend (Angular App)**  
   - Built with **Angular 16**.  
   - Functionality:
     - Displays the data from the backend (API).  
     - Runs on `http://localhost:4300` by default.  
   - Technology stack: Angular, TypeScript, HTML, CSS.

---

## Backend Setup and Run

1. Open the Backend project in **Visual Studio**:
2. 2. Press **F5** to run the project.

- The API will be available at `http://localhost:7224`.


  ## Frontend Setup and Run

1. Open PowerShell and navigate to the Frontend folder:

```powershell
cd Terminal/TerminalFrontend_angularRahaf/package

2.Install the required dependencies:
npm install

3.Run the Angular app on port 4300:
ng serve --port 4300 --open

.The Frontend will automatically open in your browser at:
http://localhost:4300


Notes

Make sure you have Node.js
 and Angular CLI
 installed to run the Frontend.
