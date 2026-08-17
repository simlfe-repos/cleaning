# Clean build note

This project no longer compiles the legacy project-management prototype files (Data, PageModels, Utilities, old project/task pages, and their legacy models). The csproj explicitly excludes those paths so an older copy extracted over this folder cannot reintroduce their compile errors.

For the cleanest first build, close Visual Studio and delete `bin` and `obj` once, then restore/build the solution.

The current application is the carpet-cleaning manager under `Pages/Customers`, `Pages/Orders`, `Pages/Management`, `Pages/Dashboard`, `Pages/Login`, `Pages/Signup`, and `Pages/Settings`.
