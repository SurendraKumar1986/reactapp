
# Step 1: Use Node.js image
FROM node:22-alpine AS build

# Step 2: Set working directory
WORKDIR /app

# Step 3: Copy package files from React folder
COPY reactapp/package*.json ./

# Step 4: Install dependencies
RUN npm ci

# Step 5: Copy React application source code
COPY reactapp/ .

# Step 6: Expose port
EXPOSE 8090

# Step 7: Start React development server
CMD ["npm", "run", "dev", "--", "--host", "0.0.0.0", "--port", "8090", "--strictPort"]
