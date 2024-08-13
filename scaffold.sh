#!/bin/bash

# Vars

CONNECTION_STRING="Host=localhost;Database=sgp_dev;Username=felrichdev;Password=felrichdev."
OUTPUT_DIR="Models"

# Scaffold the models
echo "Scaffolding models..."

dotnet ef dbcontext scaffold "$CONNECTION_STRING" Npgsql.EntityFrameworkCore.PostgreSQL -o $OUTPUT_DIR -c ApplicationDbContext --force

echo "Models successfully scaffolded."