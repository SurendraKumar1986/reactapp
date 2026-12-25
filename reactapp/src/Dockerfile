
# Step 1: Use Node.js image
FROM node:22-alpine AS build

# Step 2: Set working directory
WORKDIR /app

# Step 3: Copy package files
COPY package*.json ./

# Step 4: Install dependencies
RUN npm ci

# Step 5: Copy application source code
COPY . .

# Step 9: Expose port 80
EXPOSE 8090

CMD ["npm", "run","dev", "--", "--host","0.0.0.0","--strictPort"]

