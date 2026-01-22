# Running Todo App from File System

## 🚀 Quick Start

### Step 1: Start the API Server
```bash
cd TodoApi
dotnet run --urls "http://localhost:5195"
```

### Step 2: Open the HTML File
Simply double-click on `wwwroot/index.html` or open it in your browser using:
- **File Menu**: File → Open → Select `index.html`
- **Drag & Drop**: Drag `index.html` into your browser
- **Direct Path**: Type the full file path in browser address bar

## ✅ What's Configured

- **CORS Enabled**: API accepts requests from `file://` URLs
- **API URL**: Hardcoded to `http://localhost:5195/api/todos`
- **All Features Work**: Add, view, complete, delete tasks

## 🔧 If You Need Different Port

If your API runs on a different port, update line 271 in `index.html`:
```javascript
const API_BASE_URL = 'http://localhost:YOUR_PORT/api/todos';
```

## 🌐 Browser Compatibility

All modern browsers support this setup:
- ✅ Chrome
- ✅ Firefox  
- ✅ Safari
- ✅ Edge

The app will work directly from your file system while connecting to the API server!