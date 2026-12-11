FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy

# Install Winnovative PDF dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-arm64-net8.0/ .

# Ensure execute permissions for Winnovative PDF HTML to PDF runtime
RUN chmod +x /app/winnovative_runtimes/linux-arm64/native/winnovative_loadhtml

# Ensure execute permissions for Winnovative PDF Processor runtime
RUN chmod +x /app/winnovative_runtimes/linux-arm64/native/winnovative_pdfprocessor

# Expose the port used by the app
EXPOSE 27101

# Set the ASP.NET Core application to listen on port 27101
ENV ASPNETCORE_URLS=http://+:27101

# Start the application
ENTRYPOINT ["dotnet", "Winnovative_Next_AspNetDemo_Linux.Arm64_net8.0.dll"]
