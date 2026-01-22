#!/bin/bash
cd TodoApi
dotnet publish -c Release -o out
dotnet out/TodoApi.dll --urls http://0.0.0.0:$PORT