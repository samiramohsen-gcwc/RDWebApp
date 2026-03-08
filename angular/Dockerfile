# Use official node image as the base image
FROM node:latest as build

# Set the working directory
WORKDIR /source

# Add the source code to app
COPY ./angular /source/angular

# copy ./packages/app-ng2-module /usr/local/app/packages/app-ng2-module
COPY ./packages/app-ng2-module@6.4.0 /source/packages/app-ng2-module@6.4.0
COPY ./packages/bower-app-resources /source/packages/bower-app-resources

WORKDIR /source/angular
# Install all the dependencies
# RUN npm install -g yarn
ENV NODE_OPTIONS=--openssl-legacy-provider
RUN yarn
 
# Generate the build of the application
RUN npm run build
 
# Stage 2: Serve app with nginx server
# Use official nginx image as the base image
FROM nginx:latest

# Copy the build output to replace the default nginx contents.
COPY --from=build /source/angular/dist/sample-angular-app /usr/share/nginx/html

# Expose port 80
EXPOSE 80
