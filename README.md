# 🤖 HR Policy Agent

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Azure OpenAI](https://img.shields.io/badge/Azure-OpenAI-0078D4?logo=microsoftazure)
![Azure AI Search](https://img.shields.io/badge/Azure-AI%20Search-0078D4?logo=microsoftazure)
![Semantic Kernel](https://img.shields.io/badge/Semantic-Kernel-yellow?logo=microsoft)
![License](https://img.shields.io/badge/license-MIT-green)

An intelligent, AI-powered HR Policy Assistant built on **.NET 10**, **Azure OpenAI**, and **Azure AI Search**. HR Policy Agent uses a **Retrieval-Augmented Generation (RAG)** pipeline to answer employee questions with grounded, accurate responses sourced directly from company HR policy documents — never from hallucinated data.

---

## 📋 Table of Contents

- [Description](#-description)
- [Features](#-features)
- [Architecture](#-architecture)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Configuration](#-configuration)
- [Usage](#-usage)
- [API Reference](#-api-reference)
- [Contributing](#-contributing)
- [License](#-license)

---

## 📖 Description

HR Policy Agent enables employees to ask natural-language questions about company HR policies and receive precise, cited answers instantly — without waiting for HR representatives to respond manually.

The system ingests HR policy PDF documents, chunks and embeds them into **Azure AI Search**, and at query time retrieves the most relevant chunks to feed as grounded context to **Azure OpenAI (GPT-4o)** via **Microsoft Semantic Kernel**. The model is strictly instructed to answer only from the retrieved context, making hallucination virtually impossible.

---

## ✨ Features

- **RAG Pipeline** — Retrieval-Augmented Generation ensures every answer is grounded in real policy text
- **Anti-hallucination Design** — The LLM is system-prompted to respond only from retrieved context; if an answer is not found it explicitly says so
- **PDF Ingestion** — Automatically loads, chunks (with configurable overlap), and embeds HR policy PDFs into Azure AI Search
- **Semantic Vector Search** — Uses Azure OpenAI embeddings + Azure AI Search for nearest-neighbour retrieval
- **Web UI** — Razor-based web interface for employees to ask questions directly in the browser
- **REST API** — Clean `POST /api/hr/ask` endpoint for integration with other systems
- **Modular Architecture** — Clean layered solution with clear separation of concerns across 6 projects
- **Configurable Chunking** — Adjustable chunk size and overlap to balance context quality vs. token cost
- **Source Citations** — Responses include source document names and page references

---

## 🏗️ Architecture

```
Employee Question
       │
       ▼
┌─────────────────┐
│   Web UI / API  │  (HRPolicyAgent.Api)
└────────┬────────┘
         │
         ▼
┌─────────────────┐     ┌──────────────────────┐
│  HrAgentService │────▶│  VectorSearchService  │
│ (Semantic Kernel│     │  (Azure AI Search)    │
│    + RAG)       │     └──────────────────────┘
└────────┬────────┘              ▲
         │                       │ indexed by
         │              ┌────────┴────────────┐
         │              │ PolicyIngestionPipeline│
         │              │  PDF → Chunk → Embed  │
         │              │  → Upload to Index    │
         │              └─────────────────────-─┘
         ▼
┌─────────────────┐
│  Azure OpenAI   │
│  (GPT-4o chat   │
│   completion)   │
└─────────────────┘
```

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 10 |
| Web Framework | ASP.NET Core (MVC + Razor Views + REST API) |
| AI Orchestration | Microsoft Semantic Kernel |
| LLM | Azure OpenAI — GPT-4o |
| Embeddings | Azure OpenAI — text-embedding-ada-002 |
| Vector Search | Azure AI Search |
| PDF Parsing | PdfPig |
| Dependency Injection | Microsoft.Extensions.DependencyInjection |

---

## 📁 Project Structure

```
HRPolicyAgent/
├── src/
│   ├── HRPolicyAgent.Api/              # ASP.NET Core host — Web UI, REST API, DI wiring
│   │   ├── Controllers/
│   │   │   ├── HomeController.cs       # Razor UI controller (GET/POST /)
│   │   │   └── HrAgentController.cs    # REST API controller (POST /api/hr/ask)
│   │   ├── Extensions/
│   │   │   ├── AiServiceExtensions.cs          # Registers AI services
│   │   │   ├── VectorStoreServiceExtensions.cs  # Registers vector search
│   │   │   └── IngestionServiceExtensions.cs    # Registers ingestion pipeline
│   │   └── Models/
│   │       ├── AskRequest.cs           # API request model
│   │       ├── AskResponse.cs          # API response model
│   │       └── AskViewModel.cs         # Razor view model
│   │
│   ├── HRPolicyAgent.AI/               # AI layer — Semantic Kernel, prompts, LLM services
│   │   ├── Kernel/KernelFactory.cs     # Builds the Semantic Kernel instance
│   │   ├── Prompts/HrPrompts.cs        # System prompt + RAG prompt template
│   │   ├── Services/HrAgentService.cs  # Core RAG pipeline orchestrator
│   │   ├── Services/AzureOpenAILLMService.cs
│   │   ├── Services/AzureOpenAIEmbeddingService.cs
│   │   └── Configuration/AzureOpenAIOptions.cs
│   │
│   ├── HRPolicyAgent.VectorStore/      # Vector search — Azure AI Search integration
│   │   ├── Services/VectorSearchService.cs     # Azure AI Search + embedding query
│   │   ├── Services/InMemoryVectorStore.cs     # In-memory store (no Azure Search needed locally)
│   │   └── Configuration/AzureSearchOptions.cs
│   │
│   ├── HRPolicyAgent.Ingestion/        # PDF ingestion pipeline
│   │   ├── PolicyIngestionPipeline.cs  # Orchestrates: Load → Chunk → Embed → Upload
│   │   ├── Chunking/TextChunker.cs     # Sliding-window text chunker
│   │   ├── Embeddings/EmbeddingGenerator.cs
│   │   └── Storage/SearchIndexUploader.cs
│   │
│   ├── HRPolicyAgent.Core/             # Domain contracts — interfaces & entities only
│   │   ├── Entities/HrPolicyChunk.cs
│   │   └── Interfaces/
│   │       ├── IHrAgentService.cs
│   │       ├── IVectorSearchService.cs
│   │       ├── IVectorStore.cs
│   │       ├── IEmbeddingService.cs
│   │       └── ILLMService.cs
│   │
│   └── HRPolicyAgent.Shared/           # Cross-cutting: constants, shared config, models
│       ├── Constants/AgentConstants.cs
│       ├── Configuration/EmbeddingOptions.cs
│       └── Models/Result.cs
│
└── tests/                              # Unit test projects (coming soon)
```

---

## ✅ Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- An **Azure subscription** with the following resources:
  - **Azure OpenAI** service with:
    - A chat completion deployment (e.g. `gpt-4o`)
    - An embedding deployment (e.g. `text-embedding-ada-002`)
  - **Azure AI Search** service with an index for HR policy chunks
- Visual Studio 2022+ or VS Code (optional)

---

## ⚙️ Installation

### 1. Clone the repository

```bash
git clone https://github.com/your-org/HRPolicyAgent.git
cd HRPolicyAgent
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Build the solution

```bash
dotnet build
```

---

## 🔧 Configuration

All settings are loaded from `appsettings.json` in the `HRPolicyAgent.Api` project. Copy the template and fill in your Azure credentials:

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://<your-resource>.openai.azure.com/",
    "ApiKey": "<your-azure-openai-api-key>",
    "ChatDeployment": "gpt-4o",
    "EmbeddingDeployment": "text-embedding-ada-002"
  },
  "AzureSearch": {
    "Endpoint": "https://<your-search-service>.search.windows.net",
    "ApiKey": "<your-azure-search-api-key>",
    "IndexName": "hr-policies"
  }
}
```

> **Security:** Never commit real API keys. Use [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) or environment variables for local development, and Azure Key Vault for production.

```bash
# Set secrets via .NET User Secrets (recommended for local dev)
cd src/HRPolicyAgent.Api
dotnet user-secrets set "AzureOpenAI:ApiKey" "<your-key>"
dotnet user-secrets set "AzureSearch:ApiKey" "<your-key>"
```

---

## 🚀 Usage

### Run the application

```bash
cd src/HRPolicyAgent.Api
dotnet run
```

The app starts on `https://localhost:5001` by default.

### Web UI

Navigate to `https://localhost:5001` in your browser. Type an HR policy question into the form and submit — the grounded answer will be displayed on screen.

### Ingest HR Policy Documents

Before querying, you must ingest your HR policy PDFs to populate the Azure AI Search index. Use the `PolicyIngestionPipeline` which is registered in DI and can be triggered via a startup call or dedicated endpoint:

```csharp
// Example: trigger ingestion on startup
var pipeline = app.Services.GetRequiredService<PolicyIngestionPipeline>();
await pipeline.IngestAsync("path/to/your/hr-policy.pdf");
```

The pipeline will:
1. Parse the PDF page by page using **PdfPig**
2. Chunk text into ~400-word windows with 50-word overlap
3. Generate embeddings via **Azure OpenAI**
4. Upload all chunks to **Azure AI Search**

---

## 📡 API Reference

### `POST /api/hr/ask`

Ask a question about HR policies.

**Request Body**

```json
{
  "question": "How many days of annual leave am I entitled to?"
}
```

**Success Response** `200 OK`

```json
{
  "question": "How many days of annual leave am I entitled to?",
  "answer": "According to the Annual Leave Policy (leave-policy.pdf), full-time employees are entitled to 25 days of annual leave per year...",
  "generatedAt": "2025-01-15T10:30:00Z"
}
```

**Error Responses**

| Status | Description |
|--------|-------------|
| `400 Bad Request` | `question` is empty or missing |
| `500 Internal Server Error` | Azure service error or unhandled exception |

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/your-feature-name`
3. Commit your changes: `git commit -m 'feat: add some feature'`
4. Push to the branch: `git push origin feature/your-feature-name`
5. Open a Pull Request

### Guidelines

- Follow existing code style and project conventions
- Add unit tests for new functionality in the appropriate `tests/` project
- Keep PRs focused and small — one feature or fix per PR
- Update this README if your change affects setup, configuration, or usage

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
