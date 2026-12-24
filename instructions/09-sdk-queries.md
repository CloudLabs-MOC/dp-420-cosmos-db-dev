# Lab 06: Execute a query with the Azure Cosmos DB for NoSQL SDK

## Estimated Timing: 30 minutes

## Lab Scenario

The latest version of the .NET SDK for Azure Cosmos DB for NoSQL makes it easier than ever to query a container and asynchronously iterate over result sets using the latest best practices and language features from C#.

This library has special functionality to make it easier to query Azure Cosmos DB using [https://learn.microsoft.com/en-us/dotnet/api/microsoft.azure.cosmos.feediterator?view=azure-dotnet].

In this lab, you'll use a feed iterator to iterate over a large result set returned from Azure Cosmos DB for NoSQL. You will use the .NET SDK to query and iterate over results.

## Lab Objectives

In this lab, you will complete the following tasks:
- Task 1: Prepare your development environment.
- Task 2: Create an Azure Cosmos DB for NoSQL account.
- Task 3: Seed the Azure Cosmos DB for NoSQL account with data.
- Task 4: Iterate over the results of a SQL query using the SDK.



## Architecture Diagram

![image](architecturedia/lab9.png)

## Task 1: Prepare your development environment

In this task, you will prepare your development environment for working with Azure Cosmos DB by setting up Visual Studio Code.

1. Start **Visual Studio Code** from the desktop.

     ![Visual Studio Code Icon](./media/vscode1.jpg)

2. Select the **Extensions (1)** blade from the left panel. Search with **C# (2)** and select **Install (3)** to install the extension. Wait for the Installation to complete.

    ![06](media/New-image50.png)

3. Select the **File (1)** option on the top left of the screen, from the pane options, select **Open Folder (2)**. 

    ![06](media/c3.png)

4. Navigate to **C:\AllFiles (1)**, select **dp-420-cosmos-db-dev-main (2)** and click on **Select Folder (3)**.

    ![06](media/c2.png)

5. If **When Do you trust the author of the files in this folder** click on **Yes, I trust the authors**.

## Task 2: Create an Azure Cosmos DB for NoSQL account

In this task, you will create an Azure Cosmos DB account using the API for NoSQL. After provisioning the account, you'll retrieve the necessary connection details, including the endpoint (URI) and primary key. These credentials will allow you to connect to the Cosmos DB account using the Azure SDK or another SDK of your choice.

Azure Cosmos DB is a cloud-based NoSQL database service that supports multiple APIs. When provisioning an Azure Cosmos DB account for the first time, you will select which of the APIs you want the account to support (for example, **API for MongoDB** or **API for NoSQL**). Once the Azure Cosmos DB for NoSQL account is done provisioning, you can retrieve the endpoint and key and use them to connect to the Azure Cosmos DB for NoSQL account using the Azure SDK for .NET or any other SDK of your choice.

1. Navigate back to  Azure Portal page, in Search resources, services and docs (G+/) box at the top of the portal, enter **Azure Cosmos DB (1)**, and then select **Azure Cosmos DB (2)** under services.

   ![06](media/L1E1T1S1.png)
   
1. Select **+ Create (1)** under **Azure Cosmos DB for NoSQL**.

    ![06](media/L1E1T1S2.png)

    - Click on **Create (2)** to create **Azure Cosmos DB for NoSQL** account.

      ![06](media/New-image3.png)

1. Specify the following settings, leaving all remaining settings to their default values, and select **Next: Global Distribution (9)**:

    | **Setting**         | **Value** |
    | --------------------|--------------------------------------------------- |
    | **Workload Type**   | *Production* (1) |
    | **Subscription**    | *Your existing Azure subscription* (2) |
    | **Resource group**  | *Select an existing Cosmosdb-<inject key="DeploymentID" enableCopy="false"/>* (3) |
    | **Account Name**    | *sql-<inject key="DeploymentID" enableCopy="false"/>* (4) |
    | **Location**        | *Choose the default region* (5) |
    | **Capacity mode**   | *Provisioned throughput* (6) |
    | **Apply Free Tier Discount** | *Do Not Apply* (7) |
    | **Limit the total amount of throughput that can be provisioned on this account** | *Unchecked* (8) |

     ![06](media/c12.png)

     ![06](media/c13.png)

1. Click on **Next: Networking** on the Global Distribution page. Select **All networks (1)** for the **Connectivity method** and click on **Review + Create (2)**. 

    ![06](media/c14.png)

1. Once after validation passed click on **Create**.

1. Wait for the deployment task to complete before continuing with this task.

1. Select **Go to resources**.

    ![06](media/New-image6.png)

1. On the newly created **Azure Cosmos DB** account under **Settings (1)** navigate to the **Keys (2)** pane. This pane contains the connection details and credentials necessary to connect to the account from the SDK.

    ![06](media/L2E1T1S8.png)

1. This pane contains the connection details and credentials necessary to connect to the account from the SDK. Specifically:

    - Record the value of the **URI (1)** field. You will use this **endpoint** value later in this exercise.

    - Record the value of the **PRIMARY KEY (2)** field. You will use this **key** value later in this exercise.

        ![06](media/M8E1T1S9.png)

    - Notice the **Primary Connection String** field on the same page **(1)**. Click in the **eye** icon **(2)**. Copy the value you will use this **connection string** value later in this exercise **(3)**.

        ![06](media/L2E1T1S10.png)    
        
1. Switch back to **Visual Studio Code**.

    > **Congratulations** on completing the lab! Now, it's time to validate it. Here are the steps:
    > - Hit the Validate button for the corresponding task. If you receive a success message, you have successfully validated the lab. 
    > - If not, carefully read the error message and retry the step, following the instructions in the lab guide.
    > - If you need any assistance, please contact us at cloudlabs-support@spektrasystems.com. We are available 24/7 to help you out.

    <validation step="1365501c-f12d-434e-9c4f-6262ecb20955" />

## Task 3: Seed the Azure Cosmos DB for NoSQL account with data

In this task, you will install the cosmicworks command-line tool to seed your Azure Cosmos DB for NoSQL account with sample product data by running a command that includes your account's endpoint and key.

The [cosmicworks][nuget.org/packages/cosmicworks] command-line tool deploys sample data to any Azure Cosmos DB for NoSQL account. The tool is open-source and available through NuGet. You will install this tool to the Azure Cloud Shell and then use it to seed your database.

1. In **Visual Studio Code**, open the **Terminal** menu by selecting **... (ellipses) (1)** > **Terminal (2)** > **New Terminal (3)** to open a new terminal with your existing instance.

    ![06](media/New-image36.png)

1. Install the [cosmicworks][nuget.org/packages/cosmicworks] command-line tool for global use on your machine.

    ```
    dotnet tool install cosmicworks --global --version 2.*
    ```

    ![06](media/c15.png)    

     >**Note**: This command may take a couple of minutes to complete. This command will output the warning message (*Tool 'cosmicworks' is already installed) if you have already installed the latest version of this tool in the past.

1. Once the Installation is completed, make sure to close the **Visual Studio Code** and re-open it to perform the below command.

1. Run the following command cosmicworks to seed your Azure Cosmos DB account with the following command-line options:

    | **Option**       | **Value** |
    | ---------------- | ----------|
    | **CONNECTION STRING**   | *The Primary Connection String value you copied earlier in this lab* |

    ```
    cosmicworks --connection-string "<CONNECTION_STRING>" --disable-hierarchical-partition-keys 
    ```

    > **Note:** If you get an error while running the above command, **close** the visual studio code and **re-open** to run the above command.

1. Wait for the **cosmicworks** command to finish populating the account with a database, container, and items.

   ![06](media/c16.png)
   
    >**Note**: If you're getting an error, close the visual studio code reopen it and try to run the command once again.

1. Close the integrated terminal.

## Task 4: Iterate over the results of a NoSQL query using the SDK

In this task, you will modify a C# script to connect to your Cosmos DB, execute a SQL query to retrieve all products, and use a feed iterator loop to display each product's ID, name, and price. This task helps reinforce querying and data handling in a NoSQL environment with the Azure Cosmos DB SDK.

You will now use a feed iterator to create a simple loop over paginated results from Azure Cosmos DB. Behind the scenes, the SDK will manage the feed iterator and make sure subsequent requests are invoked correctly.

1. In **Visual Studio Code**, in the **Explorer** pane, browse to the **09-execute-query-sdk (1)** folder.

    - Open the **product.cs (2)** code file.
    - Observe the **Product** class and its corresponding properties. Specifically, this lab will use the **id**, **name**, and **price** properties.

      ![06](media/c17.png)    

1. Back in the **Explorer** pane of **Visual Studio Code**, open the **script.cs** code file.

1. Update the existing variable named **endpoint** with its value set to the **endpoint** of the Azure Cosmos DB account you created earlier.
  
    ```
    string endpoint = "<cosmos-endpoint>";
    ```

    >**Note**: For example, if your endpoint is: **https&shy;://dp420.documents.azure.com:443/**, then the C# statement would be: **string endpoint = "https&shy;://dp420.documents.azure.com:443/";**.

1. Update the existing variable named **key** with its value set to the **key** of the Azure Cosmos DB account you created earlier.

    ```
    string key = "<cosmos-key>";
    ```

    ![06](media/c-21.png)     

     >**Note**: For example, if your key is: **fDR2ci9QgkdkvERTQ==**, then the C# statement would be: **string key = "fDR2ci9QgkdkvERTQ==";**.

1. Remove the `12` th line, `Container container = await database.CreateContainerIfNotExistsAsync("products", "/categoryId");`.

    ![06](media/c22.png) 

1. Add the below Statement.

    ```
    Container container = database.GetContainer("products");
    ```

    ![06](media/c23.png) 

1. At end of the script add the below command to create a new variable named **sql** of type *string* with a value of **SELECT * FROM products p**:

    ```
    string sql = "SELECT * FROM products p";
    ```

1. Create a new variable of type [QueryDefinition] [learn.microsoft.com/dotnet/api/azure.cosmos.querydefinition] passing in the **sql** variable as a parameter to the constructor:

    ```
    QueryDefinition query = new (sql);
    ```

1. Create a new feed iterator by invoking the generic [GetItemQueryIterator](https://learn.microsoft.com/dotnet/api/microsoft.azure.cosmos.container.getitemqueryiterator) method of the [Container](https://learn.microsoft.com/dotnet/api/microsoft.azure.cosmos.container) class, passing in the **query** variable as a parameter. Then loop with **while (iterator.HasMoreResults)**, calling **ReadNextAsync** to fetch each page of results, and use an inner **foreach** loop to process the **Product** items in the page:

    ```
    FeedIterator<Product> iterator = container.GetItemQueryIterator<Product>(query);

    while (iterator.HasMoreResults)
    {
        FeedResponse<Product> page = await iterator.ReadNextAsync();
        foreach (Product product in page)
        {
        }
    }
    ```

1. Within the inner **foreach** loop, use the built-in **Console.WriteLine** static method to format and print the **id**, **name**, and **price** properties of the **product** variable:

    ```
    Console.WriteLine($"[{product.id}]\t{product.name,35}\t{product.price,15:C}");
    ```

1. Once you are done, your code file should now include:
  
    ```
    using System;
    using Microsoft.Azure.Cosmos;

    string endpoint = "<cosmos-endpoint>";

    string key = "<cosmos-key>";

    CosmosClient client = new CosmosClient(endpoint, key);

    Database database = await client.CreateDatabaseIfNotExistsAsync("cosmicworks");

    Container container = await database.CreateContainerIfNotExistsAsync("products", "/categoryId");

    string sql = "SELECT * FROM products p";
    QueryDefinition query = new (sql);

    FeedIterator<Product> iterator = container.GetItemQueryIterator<Product>(query);

    while (iterator.HasMoreResults)
    {
        FeedResponse<Product> page = await iterator.ReadNextAsync();
        foreach (Product product in page)
        {
            Console.WriteLine($"[{product.id}]\t{product.name,35}\t{product.price,15:C}");
        }
    }
    ```

    ![06](media/c24.png)    

1. Press **Ctrl+S** to **Save** the script.cs file.

1. In **Visual Studio Code**, open the context menu for the **09-execute-query-sdk** folder, right click on the folder **(1)** and then select **Open in Integrated Terminal (2)** to open a new terminal instance.

    ![06](media/c25.png)

1. Build and run the project using the [dotnet run][learn.microsoft.com/dotnet/core/tools/dotnet-run] command:

    ```
    dotnet run
    ```

1. The script will now output every product in the container.

    ![06](media/c26.png)

1. Close the integrated terminal.

1. Close **Visual Studio Code**.

## Summary 

In this lab, you set up Visual Studio Code and created an Azure Cosmos DB for NoSQL account. After seeding the database with product data using the cosmicworks tool, you modified a C# script to query the database asynchronously. You used the Cosmos DB SDK to execute a SQL query, iterate over the results using an asynchronous loop, and display product information efficiently. This lab provided hands-on experience in querying and handling data in Azure Cosmos DB using .NET SDK and C#.


## Review

In this lab, you have completed:

- Prepared your development environment for building applications with the Azure Cosmos DB for NoSQL SDK.
- Created an Azure Cosmos DB for NoSQL account.
Seeded the Azure Cosmos DB for NoSQL account with sample data.
- Used the Azure Cosmos DB for NoSQL .NET SDK to execute a SQL query and iterate through the query results.

## You have successfully completed the lab
