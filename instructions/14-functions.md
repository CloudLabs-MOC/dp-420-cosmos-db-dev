# Lab 08: Process Azure Cosmos DB for NoSQL data using Azure Functions

## Estimated Timing: 60 minutes

## Lab Scenario

The Azure Cosmos DB trigger for Azure Functions is implemented using a change feed processor. You can create functions that respond to create and update operations in your Azure Cosmos DB for NoSQL container with this knowledge. If you have implemented a change feed processor manually, the setup for Azure Functions is similar.

## Lab Objectives

In this lab, you will complete the following tasks:
- Task 1: Create an Azure Cosmos DB for NoSQL account
- Task 2: Create Application Insight
- Task 3: Create an Azure Function app for the .NET 10 isolated worker
- Task 4: Build and run the Azure Cosmos DB-triggered function
- Task 5: Seed your Azure Cosmos DB for NoSQL account and observe the function

## Architecture Diagram

![image](architecturedia/lab14.png)

## Task 1: Create an Azure Cosmos DB for NoSQL account

In this task, you will provision an Azure Cosmos DB SQL account, configuring essential settings and retrieving the necessary connection details for future development.

Azure Cosmos DB is a cloud-based NoSQL database service that supports multiple APIs. When provisioning an Azure Cosmos DB account for the first time, you will select which of the APIs you want the account to support (for example, **API for MongoDB** or **API for NoSQL**). Once the Azure Cosmos DB for NoSQL account is done provisioning, you can retrieve the endpoint and key and use them to connect to the Azure Cosmos DB for NoSQL account using the Azure SDK for .NET or any other SDK of your choice.

1. On **Azure Portal** page, in Search resources, services and docs (G+/) box at the top of the portal, enter **Azure Cosmos DB (1)**, and then select **Azure Cosmos DB (2)** under services.

   ![06](media/L1E1T1S1.png)
   
1. Select **+ Create (1)** under **Azure Cosmos DB for NoSQL**.

    ![06](media/L1E1T1S2.png)

    - Click on **Create (2)** to create **Azure Cosmos DB for NoSQL** account.

      ![06](media/New-image3.png)

1. Specify the following settings, leaving all remaining settings to their default values, and select **Review + create (9)**:

    | **Setting** | **Value** |
    | :--- | :--- |
    | **Workload Type** | *Learning* **(1)** |    
    | **Subscription** | *Your existing Azure subscription* **(2)** |
    | **Resource group** | *Select an existing Cosmosdb-<inject key="DeploymentID" enableCopy="false"/>* **(3)** |
    | **Account Name** | *sql-<inject key="DeploymentID" enableCopy="false"/>* **(4)** |
    | **Location** | *Choose any available region* **(5)** |
    | **Capacity mode** | *Provisioned throughput* **(6)** |
    | **Apply Free Tier Discount** | *Do Not Apply* **(7)** |
    | **Limit total account throughput** | *Disable* **(8)** |        

    ![06](media/c28.png) 
    ![06](media/c29.png)        
   
1. Once after validation passed click on **Create**.

1. Wait for the deployment task to complete before continuing with this task.

1. Select **Go to resources**. On the newly created **Azure Cosmos DB** account under **Settings (1)** navigate to the **Keys (2)** pane.

    ![06](media/New-image6.png)

    ![06](media/L2E1T1S8.png)

1. This pane contains the connection details and credentials necessary to connect to the account from the SDK. Specifically:

    - Record the value of the **URI (1)** field. You will use this **endpoint** value later in this exercise.

    - Record the value of the **PRIMARY KEY (2)** field. You will use this **key** value later in this exercise.

        ![06](media/M8E1T1S9.png)

    - Notice the **Primary Connection String** field on the same page **(1)**. Click in the **eye** icon **(2)**. Copy the value you will use this **connection string** value later in this exercise **(3)**.

        ![06](media/L2E1T1S10.png)    

1. Select **Data Explorer** from the resource menu.

     >**Note**: Click the "X" button on the pop-up, which is commonly located at the top right corner.

1. In the **Data Explorer** pane, expand **+ New Container (1)** and then select **+ New Database (2)** from the drop down.

    ![06](./media/M9E1T1S9.png)
      
1. In the **New Database** pane, configure the following settings and then click **OK (2)**.

    | Setting | Value |
    |----------|-------|
    | **Database id (1)** | `cosmicworks` |

    ![06](media/CDB30.png)

1. Back in the **Data Explorer** pane, observe the **cosmicworks** database node within the hierarchy.

      ![06](media/M9E1T1S11.png)
   
1. In the **Data Explorer** pane, click **New Container (1)** and then select **New Container (2)**.

     ![06](media/M9E1T1S12.png)

1. In the **New Container** pane, configure the following settings and then click **OK (7)**.

    | Setting | Value |
    |----------|-------|
    | **Database id (1)** | Select **Use existing** |
    | **Database name (2)** | `cosmicworks` |
    | **Container id (3)** | `products` |
    | **Partition key (4)** | `/category/name` |
    | **Container throughput (5)** | **Manual** |
    | **Container Required RU/s (6)** | `1000` |

    ![06](media/CDB31.png)    

1. Back in the **Data Explorer** pane, expand the **cosmicworks** database node and then observe the **products** container node within the hierarchy.

1. In the **Data Explorer** pane, click **New Container (1)** and then select **New Container (2)**.

    ![06](media/M9E1T1S15.png)

1. In the **New Container** pane, configure the following settings and then click **OK (7)**.

    | Setting | Value |
    |----------|-------|
    | **Database id (1)** | Select **Use existing** |
    | **Database name (2)** | `cosmicworks` |
    | **Container id (3)** | `productslease` |
    | **Partition key (4)** | `/id` |
    | **Container throughput (5)** | **Manual** |
    | **Container Required RU/s (6)** | `1000` |

      ![06](media/CDB32.png)
   
1. Back in the **Data Explorer** pane, expand the **cosmicworks** database node and then observe the **productslease** container node within the hierarchy.

     ![06](media/M9E1T1S17.png)
   
1. Return to the **Home** of the Azure portal.

    > **Congratulations** on completing the task! Now, it's time to validate it. Here are the steps:
    > - Hit the Validate button for the corresponding task. If you receive a success message, you can proceed to the next task. 
    > - If not, carefully read the error message and retry the step, following the instructions in the lab guide.
    > - If you need any assistance, please contact us at cloudlabs-support@spektrasystems.com. We are available 24/7 to help you out.
    
    <validation step="8ec90c15-4d62-42be-8eff-76a215f8689b" />

## Task 2: Create Application Insight

In this task, you'll set up Azure Application Insights to monitor your Azure Function application. First, you'll create a Log Analytics workspace, which will store monitoring data. Then, you'll create an Application Insights instance and link it to the Log Analytics workspace, enabling you to track the performance and activity of your application.

1. On **Azure Portal** page, in Search resources, services and docs (G+/) box at the top of the portal, enter **Log Analytics workspaces (1)**, and then select **Log Analytics workspaces (2)** under services.

    ![06](media/M9E1T2S1.png)
        
1. Select to **+ Create** a new *Log Analytics* workspace.

    ![06](media/M9E1T2S2.png)

1. In the **Log Analytics workspace** dialog, enter the following values for each setting, and then select **Review + Create (5)**: 

    | **Setting** | **Value** |
    | :--- | :--- |
    | **Subscription** | *Your existing Azure subscription* **(1)** |
    | **Resource group** | *Select an existing or create a new resource group* **(2)** |
    | **Name** | *``lab14laworkspace``* **(3)** |
    | **Location** | *Choose any available region* **(4)** |

     ![06](media/New-image90.png)

1. Then select **Create**:     
   
1. In the **Azure portal**, search for **Application Insights (1)** in the search bar and select **Application Insights (2)** from the search results.

    ![06](media/New-image91.png)

1. Select to **+ Create** a new *Application Insight*.

      ![06](media/M9E1T2S6.png)

1. In the **Application Insights** dialog, enter the following values for each setting, and then select **Review + Create (5)**: 

    | **Setting** | **Value** |
    | :--- | :--- |
    | **Subscription (both entries)** | *Your existing Azure subscription* **(1)** |
    | **Resource group** | *Select an existing Cosmosdb-<inject key="DeploymentID" enableCopy="false"/>* **(2)** |
    | **Name** | **``lab14appinsight`` (3)** |
    | **Location** | **Choose any available region (4)** |
    | **Log Analytics Workspace** | **lab14laworkspace (5)** |

    ![06](media/CDB34.png)

1. Then select **Create**:    

    ![06](media/CDB35.png)
     
1. You should now be able to monitor your application function.

    > **Congratulations** on completing the task! Now, it's time to validate it. Here are the steps:
    > - Hit the Validate button for the corresponding task. If you receive a success message, you can proceed to the next task. 
    > - If not, carefully read the error message and retry the step, following the instructions in the lab guide.
    > - If you need any assistance, please contact us at cloudlabs-support@spektrasystems.com. We are available 24/7 to help you out.
    
    <validation step="d6eb6de3-1d82-40ff-a083-c08a5887fd64" />

## Task 3: Create an Azure Function app for the .NET 10 isolated worker

In this task, you'll create an Azure Function app that runs the **.NET 10 (LTS) isolated worker** model. The older in-process model reached end of support on November 10, 2026, so Azure Functions apps now run your code in a separate worker process that you build and deploy as a compiled project. You'll set up the Function app in the Azure portal and give it the connection string for your Azure Cosmos DB account.

1. Select **+ Create a resource** on Azure portal home page.

1. Search for **Functions** and select **Function app**, then select **Function App** on the marketplace page and click on **Create**.

1. On the **Select a hosting option** page, select **Flex Consumption** or **App Service** (whichever is available in your region) and then click **Select (2)**. **Flex Consumption (1)** is selected by default.

    ![06](media/14-function-app-hosting.png)

1. Specify the following settings, leaving all remaining settings to their default values and then select **Review + Create (7)**.

    | **Setting** | **Value** |
    | :--- | :--- |
    | **Subscription** | *Your existing Azure subscription* **(1)** |
    | **Resource group** | *Select an existing or create a new resource group* **(2)** |
    | **Function App name** | **functionapp-<inject key="DeploymentID" enableCopy="false"/>** **(3)** |
    | **Region** | *Choose any available region* **(4)** |
    | **Runtime stack** | **.NET** **(5)** |
    | **Version** | **10 (LTS), isolated worker model** **(6)** |

    ![06](media/14-function-app-basics-1.png)

    ![06](media/14-function-app-basics-2.png)

    > **Note:** The **in-process** model is no longer offered. Make sure the version you select says **isolated worker model**.

    > **Note:** The **Flex Consumption** plan has no **Publish** setting, so there is nothing to select for it. If you chose **App Service** instead, set **Publish** to **Code**.

1. Then select **Create** and wait for the deployment task to complete before continuing with this task.

1. Select **Go to resource**, to navigate to the newly created **Azure Functions** account resource.

1. Under **Settings (1)**, select **Environment variables (2)**, and then select **+ Add (3)**. Add an application setting named **CosmosDBConnection** with the **Primary Connection String** value you copied in Task 1 as its value, then click **Apply**, and **Apply** and **Confirm** on the next page.

    ![06](media/14-function-app-environment-variables.png)

    > **Note:** The Azure Cosmos DB trigger in the function project reads its connection from the **CosmosDBConnection** setting, both locally (in **local.settings.json**) and in Azure.

> **Congratulations** on completing the task! Now, it's time to validate it. Here are the steps:
> - Hit the Validate button for the corresponding task. If you receive a success message, you can proceed to the next task. 
> - If not, carefully read the error message and retry the step, following the instructions in the lab guide.
> - If you need any assistance, please contact us at cloudlabs-support@spektrasystems.com. We are available 24/7 to help you out.
    
<validation step="3d866562-569f-41c5-8f1c-286e16e92767" />

## Task 4: Build and run the Azure Cosmos DB-triggered function (.NET 10 isolated worker)

In this task, you'll build the Azure Cosmos DB-triggered function locally as a compiled **.NET 10 isolated worker** project. The function receives a batch of your own **Product** type (**IReadOnlyList\<Product\>**, not the retired **Document** class) from the change feed, logs the number of modified items, and logs the **id** of each one. You'll run it locally with Azure Functions Core Tools against your Azure Cosmos DB account.

1. In **Visual Studio Code**, open a new terminal by selecting **... (ellipses) (1)** > **Terminal (2)** > **New Terminal (3)**.

1. Install the **.NET 10 SDK** (the lab VM ships with an older SDK), upgrade the **Azure Functions Core Tools**, and install **Azurite**, the local storage emulator that the Functions host uses for its own state:

    ```
    choco install dotnet-10.0-sdk -y
    choco upgrade azure-functions-core-tools -y
    npm install -g azurite
    ```

    > **Note:** The installation can take several minutes. Close all terminals and open a new one after it finishes so the new tools are picked up.

1. In the **Explorer** pane, open the **14-functions-isolated** folder and review these files:

    - **ItemsListener.csproj**: targets **net10.0** and references **Microsoft.Azure.Functions.Worker** and the **Microsoft.Azure.Functions.Worker.Extensions.CosmosDB** 4.x extension.
    - **Product.cs**: the **Product** type that the trigger deserializes each item into.
    - **ProductChangeFeed.cs**: the function with the **CosmosDBTrigger**.
    - **local.settings.json**: the local application settings.

1. Open **local.settings.json** and replace **\<cosmos-connection-string\>** with the **Primary Connection String** you copied in Task 1, then save the file.

    ```
    "CosmosDBConnection": "<cosmos-connection-string>"
    ```

1. Open **ProductChangeFeed.cs** and observe the trigger. It uses the 4.x attribute names **Connection**, **containerName** and **LeaseContainerName**, and binds the batch to **IReadOnlyList\<Product\>**:

    ```
    [Function("ItemsListener")]
    public void Run(
        [CosmosDBTrigger(
            databaseName: "cosmicworks",
            containerName: "products",
            Connection = "CosmosDBConnection",
            LeaseContainerName = "productslease",
            CreateLeaseContainerIfNotExists = true)]
        IReadOnlyList<Product> input)
    {
        _logger.LogInformation("# Modified Items:\t{Count}", input?.Count ?? 0);

        foreach (Product item in input)
        {
            _logger.LogInformation("Detected Operation:\t{Id}", item.Id);
        }
    }
    ```

1. In the terminal, start **Azurite** and leave it running. Then open a **second terminal** by selecting the **+** icon in the terminal panel:

    ```
    azurite --silent --location C:\azurite
    ```

1. In the second terminal, move to the project folder and start the function host:

    ```
    cd C:\AllFiles\dp-420-cosmos-db-dev-main\14-functions-isolated
    func start
    ```

1. Wait until the output lists **ItemsListener: cosmosDBTrigger** under **Functions** and shows **Job host started**. Leave both terminals running. You will generate items in the next task and come back to observe the output.

    > &#128221; The first start takes a minute because the project is built and the Azure Cosmos DB extension is loaded.
## Task 5: Seed your Azure Cosmos DB for NoSQL account and observe the function

In this task, you will use a command-line utility that creates a **cosmicworks** database and a **products** container. The tool will then create a set of items that your running function will detect through the change feed.

1. In **Visual Studio Code**, keep the terminals running **Azurite** and **func start** from the previous task, then open a **third terminal** by selecting the **+** icon in the terminal panel.
1. Install the [cosmicworks][nuget.org/packages/cosmicworks] command-line tool for global use on your machine.

    ```
    dotnet tool install cosmicworks --global --version 2.*
    ```

    > &#128161; This command may take a couple of minutes to complete. This command will output the warning message (*Tool 'cosmicworks' is already installed') if you have already installed the latest version of this tool in the past.

1. Once the Installation is completed, make sure to close the **Visual Studio Code** and re-open it to perform the below command.

1. Run cosmicworks to seed your Azure Cosmos DB account with the following command-line options:

    | **Option** | **Value** |
    | --- | --- |
    | **--connection-string** | *The Primary Connection String value you copied earlier in this lab* |

    ```
    cosmicworks --connection-string "<CONNECTION_STRING>" --number-of-products 500 --number-of-employees 0 --disable-hierarchical-partition-keys
    ```





    >**Note:** Version 2.x of the tool only creates products when you pass **--number-of-products**, and it creates employees by default, so the command above sets **--number-of-employees 0**. The tool also needs to create the **products** container itself: if it reports **Throughput is not configured** or a partition key error, delete the existing **products** container (leave **productslease** alone) and run the command again. This typically occurs because the products container already exists with a different partition key configuration.

    - If you receive this error, you can ignore it. However, to resolve it completely, delete the existing products container and rerun the command. After deleting the container, the command will execute successfully without any errors.

1. Wait for the **cosmicworks** command to finish populating the account with a database, container, and items.

1. Switch back to the terminal that is running the function host (**func start**). After a few seconds, observe the log output. The function logs the number of items in each batch and the **id** of every item that was created:

    ```
    # Modified Items:    <count>
    Detected Operation:  <item id>
    ```

    > &#128221; The seeding tool inserts the products in several batches, so you will see more than one **# Modified Items** line.

1. Press **Ctrl+C** in the function host terminal and in the Azurite terminal to stop them, and then close all terminals.

## Summary 

By completing this lab, you gained practical experience in setting up Azure Cosmos DB, creating Azure Functions, and implementing a change feed processor to handle data changes. This knowledge equips you to build responsive applications that leverage Azure's serverless architecture and NoSQL capabilities effectively.

## Review

In this lab, you accomplished the following tasks:

- Created an Azure Cosmos DB for NoSQL account.
- Created an Application Insights resource for monitoring and diagnostics.
- Created an Azure Function App for the .NET 10 isolated worker model.
- Built and ran an Azure Cosmos DB-triggered function as a compiled .NET 10 isolated worker project.
- Seeded the Azure Cosmos DB for NoSQL account with sample data to trigger and validate the function.


## You have successfully completed the lab