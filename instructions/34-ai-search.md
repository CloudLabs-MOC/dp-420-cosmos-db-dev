# Lab 34: Search with vectors, full text and hybrid ranking in Azure Cosmos DB for NoSQL

## Estimated Duration: 45 minutes

## Lab Scenario

Azure Cosmos DB for NoSQL can now rank results by meaning and by keywords in the same query. A **vector** query uses a vector embedding policy and a vector index to find items whose embeddings are closest to a query vector. A **full-text** query uses a full-text policy and index to rank items by keyword relevance with BM25. A **hybrid** query combines both rankings with Reciprocal Rank Fusion (RRF). These capabilities are part of the current DP-420 skills outline (AI retrieval) and are the building blocks for retrieval-augmented generation (RAG) and agent memory.

In this lab, you'll create a container with vector and full-text policies, load a few products, and run vector, full-text and hybrid queries from the Azure Cosmos DB for NoSQL SDK.

> **Note**: To keep the lab self-contained and fast, the products use small 3-dimensional embeddings that you type in. In a real application you would generate embeddings of 1,536 or more dimensions with an embedding model (for example, an Azure OpenAI embedding deployment in Microsoft Foundry) and use a **DiskANN** or **quantizedFlat** vector index.

## Lab Objectives

In this lab, you will complete the following tasks:
- Task 1: Connect to the Azure Cosmos DB for NoSQL account from the SDK.
- Task 2: Create a container with a vector embedding policy and a full-text policy.
- Task 3: Load products that include embeddings.
- Task 4: Run a vector query, a full-text query and a hybrid query.

## Prepare your development environment

1. Open **Visual Studio Code** from the desktop.

1. Select **File** from the top menu, select **Open Folder**, browse to **C:\AllFiles\dp-420-cosmos-db-dev-main**, and then select **Select Folder**.

1. If you see **Do you trust the authors of the files in this folder**, select **Yes, I trust the authors**.

## Task 1: Connect to the Azure Cosmos DB for NoSQL account from the SDK

In this task, you'll configure the starter project with the endpoint and key of your Azure Cosmos DB account.

1. In the **Explorer** pane, expand the **34-ai-search** folder and open **script.cs**.

    >**Note**: The **Microsoft.Azure.Cosmos** and **Newtonsoft.Json** packages are already referenced by **app.csproj**. SDK 3.65.0 requires **Newtonsoft.Json** to be referenced explicitly, so keep both references if you create your own project.

1. In the Azure portal, open the **sql-<inject key="DeploymentID" enableCopy="false"/>** Azure Cosmos DB account and select **Keys** under **Settings**. Copy the **URI** and the **PRIMARY KEY**.

1. In **script.cs**, replace **\<cosmos-endpoint\>** with the **URI** and **\<cosmos-key\>** with the **PRIMARY KEY**.

    ```
    string endpoint = "<cosmos-endpoint>";
    string key = "<cosmos-key>";
    ```

1. **Save** the **script.cs** file.

## Task 2: Create a container with a vector embedding policy and a full-text policy

In this task, you'll create a container named **searchdocs** in the **cosmicworks** database. The container stores an embedding for every item (path **/embedding**) and indexes the **/description** property for full-text search.

1. Add the following code to the end of **script.cs** to create the database reference and the container properties:

    ```
    Database database = await client.CreateDatabaseIfNotExistsAsync("cosmicworks");

    ContainerProperties props = new("searchdocs", "/categoryId");
    ```

1. Add the vector embedding policy. It declares that **/embedding** holds 3-dimensional **float32** vectors compared with **cosine** distance:

    ```
    props.VectorEmbeddingPolicy = new(new Collection<Embedding> { new() { Path = "/embedding", DataType = VectorDataType.Float32, DistanceFunction = DistanceFunction.Cosine, Dimensions = 3 } });
    ```

1. Add the vector index. Exclude the embedding path from the regular index and keep the default included path:

    ```
    props.IndexingPolicy.VectorIndexes.Add(new VectorIndexPath() { Path = "/embedding", Type = VectorIndexType.Flat });
    props.IndexingPolicy.ExcludedPaths.Add(new ExcludedPath { Path = "/embedding/*" });
    props.IndexingPolicy.IncludedPaths.Add(new IncludedPath { Path = "/*" });
    ```

    >**Note**: If you exclude a path without also adding the **/\*** included path, container creation fails with the error **The special mandatory indexing path "/\" is not provided in any of the path type sets**. The **Flat** index is used here because the data set is tiny. Use **DiskANN** or **quantizedFlat** for real workloads.

1. Add the full-text policy and index for the **/description** property:

    ```
    props.FullTextPolicy = new FullTextPolicy { DefaultLanguage = "en-US", FullTextPaths = new Collection<FullTextPath> { new FullTextPath { Path = "/description", Language = "en-US" } } };
    props.IndexingPolicy.FullTextIndexes.Add(new FullTextIndexPath { Path = "/description" });
    ```

1. Add the following code to create the container with **400** RU/s:

    ```
    Container container = await database.CreateContainerIfNotExistsAsync(props, 400);
    ```

## Task 3: Load products that include embeddings

1. Add the following code to the end of **script.cs** to create three products. The embeddings place the two saddles close to each other and the helmet far away from them:

    ```
    await container.UpsertItemAsync(new { id = "1", categoryId = "saddles", name = "Road Saddle", description = "Comfortable road bike saddle with gel padding", embedding = new float[] { 0.9f, 0.1f, 0.0f } }, new PartitionKey("saddles"));
    await container.UpsertItemAsync(new { id = "2", categoryId = "saddles", name = "Touring Saddle", description = "Wide leather touring saddle for long rides", embedding = new float[] { 0.8f, 0.3f, 0.1f } }, new PartitionKey("saddles"));
    await container.UpsertItemAsync(new { id = "3", categoryId = "helmets", name = "Mountain Helmet", description = "Lightweight helmet with ventilation for trail riding", embedding = new float[] { 0.1f, 0.9f, 0.2f } }, new PartitionKey("helmets"));
    ```

## Task 4: Run a vector query, a full-text query and a hybrid query

1. Add this helper to the end of **script.cs**. It runs a query and prints every result as JSON:

    ```
    async Task Run(string label, string sql) { Console.WriteLine(label); FeedIterator<dynamic> it = container.GetItemQueryIterator<dynamic>(sql); while (it.HasMoreResults) foreach (var r in await it.ReadNextAsync()) Console.WriteLine("  " + r); }
    ```

1. Add a **vector** query. It returns the products whose embeddings are closest to the query vector **[0.85, 0.15, 0.0]**, together with the cosine similarity score:

    ```
    await Run("Vector", "SELECT TOP 3 c.name, VectorDistance(c.embedding, [0.85, 0.15, 0.0]) AS score FROM c ORDER BY VectorDistance(c.embedding, [0.85, 0.15, 0.0])");
    ```

1. Add a **full-text** query. **FullTextScore** ranks items by BM25 relevance to the keyword **saddle**:

    ```
    await Run("Full-text", "SELECT TOP 3 c.name FROM c ORDER BY RANK FullTextScore(c.description, 'saddle')");
    ```

1. Add a **hybrid** query. **RRF** merges the vector ranking and the full-text ranking into one result order:

    ```
    await Run("Hybrid", "SELECT TOP 3 c.name FROM c ORDER BY RANK RRF(VectorDistance(c.embedding, [0.85, 0.15, 0.0]), FullTextScore(c.description, 'saddle'))");
    ```

1. **Save** the **script.cs** file. Your code file should now look like this:

    ```
    using System.Collections.ObjectModel;
    using Microsoft.Azure.Cosmos;

    string endpoint = "<cosmos-endpoint>";
    string key = "<cosmos-key>";

    CosmosClient client = new CosmosClient(endpoint, key);

    Database database = await client.CreateDatabaseIfNotExistsAsync("cosmicworks");

    ContainerProperties props = new("searchdocs", "/categoryId");
    props.VectorEmbeddingPolicy = new(new Collection<Embedding> { new() { Path = "/embedding", DataType = VectorDataType.Float32, DistanceFunction = DistanceFunction.Cosine, Dimensions = 3 } });
    props.IndexingPolicy.VectorIndexes.Add(new VectorIndexPath() { Path = "/embedding", Type = VectorIndexType.Flat });
    props.IndexingPolicy.ExcludedPaths.Add(new ExcludedPath { Path = "/embedding/*" });
    props.IndexingPolicy.IncludedPaths.Add(new IncludedPath { Path = "/*" });
    props.FullTextPolicy = new FullTextPolicy { DefaultLanguage = "en-US", FullTextPaths = new Collection<FullTextPath> { new FullTextPath { Path = "/description", Language = "en-US" } } };
    props.IndexingPolicy.FullTextIndexes.Add(new FullTextIndexPath { Path = "/description" });
    Container container = await database.CreateContainerIfNotExistsAsync(props, 400);

    await container.UpsertItemAsync(new { id = "1", categoryId = "saddles", name = "Road Saddle", description = "Comfortable road bike saddle with gel padding", embedding = new float[] { 0.9f, 0.1f, 0.0f } }, new PartitionKey("saddles"));
    await container.UpsertItemAsync(new { id = "2", categoryId = "saddles", name = "Touring Saddle", description = "Wide leather touring saddle for long rides", embedding = new float[] { 0.8f, 0.3f, 0.1f } }, new PartitionKey("saddles"));
    await container.UpsertItemAsync(new { id = "3", categoryId = "helmets", name = "Mountain Helmet", description = "Lightweight helmet with ventilation for trail riding", embedding = new float[] { 0.1f, 0.9f, 0.2f } }, new PartitionKey("helmets"));

    async Task Run(string label, string sql) { Console.WriteLine(label); FeedIterator<dynamic> it = container.GetItemQueryIterator<dynamic>(sql); while (it.HasMoreResults) foreach (var r in await it.ReadNextAsync()) Console.WriteLine("  " + r); }

    await Run("Vector", "SELECT TOP 3 c.name, VectorDistance(c.embedding, [0.85, 0.15, 0.0]) AS score FROM c ORDER BY VectorDistance(c.embedding, [0.85, 0.15, 0.0])");
    await Run("Full-text", "SELECT TOP 3 c.name FROM c ORDER BY RANK FullTextScore(c.description, 'saddle')");
    await Run("Hybrid", "SELECT TOP 3 c.name FROM c ORDER BY RANK RRF(VectorDistance(c.embedding, [0.85, 0.15, 0.0]), FullTextScore(c.description, 'saddle'))");
    ```

1. Open a terminal in the **34-ai-search** folder and run the project:

    ```
    dotnet run
    ```

1. Observe the output. The **Vector** query lists **Road Saddle** first with a score of about **0.998**, then **Touring Saddle** at about **0.976**, and **Mountain Helmet** last at about **0.27**. The **Full-text** and **Hybrid** queries list both saddles ahead of the helmet.

    >**Note**: A higher cosine similarity score means a closer match. The helmet is returned last by the full-text query because it contains none of the keyword **saddle**.

1. In the Azure portal, open **Data Explorer** for your Azure Cosmos DB account, expand **cosmicworks** > **searchdocs**, select **Items**, and confirm that the three products exist.

    ![](media/34-searchdocs-items.png)

## Summary

In this lab, you created a container with a vector embedding policy and a full-text policy, loaded items that include embeddings, and ranked results with vector, full-text and hybrid (RRF) queries from the Azure Cosmos DB for NoSQL SDK.

## Review

In this lab, you have completed:

- Connected to the Azure Cosmos DB for NoSQL account from the SDK.
- Created a container with vector and full-text policies and indexes.
- Ran vector, full-text and hybrid queries.
