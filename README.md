# Helsi

## How to run

1. **Install MongoDB**  
   - Download and install MongoDB.  
   - **Important:** To use transactions, MongoDB must be running as a **replica set (cluster)**.  
     - Transactions are **not supported** on a standalone `mongod` instance.  
     - You need:
       - A **single-node replica set** (suitable for local development).  
   - Example of starting a single-node replica set locally:
     ```bash
     mongod --replSet rs0 --dbpath /data/db
     ```
     Then, in the `mongo` shell:
     ```js
     rs.initiate()
     ```

2. **Clone this repository**  
   ```bash
   git clone https://github.com/ABCproger/Helsi.git

3. **Configure MongoDB settings.**
   ``` json
   "MongoSettings": {"Connection": "YourConnection","DatabaseName": "YourDBName"
  ```
}
