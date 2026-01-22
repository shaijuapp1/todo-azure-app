# Render Deployment Configuration

## Build Settings:
- **Build Command:** `./render-build.sh`
- **Start Command:** `dotnet TodoApi/out/TodoApi.dll --urls http://0.0.0.0:$PORT`
- **Environment:** Production

## Or use these individual commands:
- **Build Command:** `cd TodoApi && dotnet publish -c Release -o out`
- **Start Command:** `cd TodoApi && dotnet out/TodoApi.dll --urls http://0.0.0.0:$PORT`

## Environment Variables:
- `ASPNETCORE_ENVIRONMENT=Production`
- `ASPNETCORE_URLS=http://0.0.0.0:$PORT`

## Quick Deploy Steps:
1. Go to https://render.com
2. Connect GitHub repository: `shaijuapp1/todo-azure-app`
3. Choose "Web Service"
4. Use settings above
5. Deploy!