#!/bin/bash

dotnet ef dbcontext scaffold "Host=localhost;Database=sgp_dev;Username=felrichdev;Password=felrichdev." Npgsql.EntityFrameworkCore.PostgreSQL -o Models -c ApplicationDbContext --force
