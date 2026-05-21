## AI-Powered Personal Finance Assistant

1. Built with ASP.NET Core MVC and OpenAI LLM integration.
2. Allows users to ask natural language questions against personal finance data.
3. Generates intelligent finance insights using Retrieval-Augmented Generation (RAG).


## Excel based Finance Data Processing
* Reads yearly personal finance transactions directly from Excel files.
* Supports structured transaction data including:
  * Date
  * Category
  * Merchant
  * Amount
  * Payment Method
* Includes sample finance dataset with 50+ records.

## Lightweight RAG Architecture
* Implements a foundational RAG (Retrieval-Augmented Generation) pipeline.
* Retrieves relevant finance records before sending context to the LLM.
* Uses TopK retrieval to optimize prompt quality and token usage.
* Cleanly designed for future vector database and embedding upgrades.

## Natural Language Finance Queries
Users can ask questions such as:
* "How much did I spend on groceries?"
* "Show my highest travel expenses."
* "What are my monthly spending trends?"
* "Summarize my entertainment expenses."

## OpenAI API Integration
* Uses OpenAI Responses API for conversational AI responses.
* Secure API key configuration using `appsettings.json`.
* Designed to support future multi-model integration (GPT, Gemini, Claude, etc.).

## Finance Visualization Dashboard
* Displays finance summaries using interactive pie charts.
* Category-wise spending visualization using Chart.js.
* Dynamically generated chart data based on user queries.

# Tech Stack
* ASP.NET Core MVC (.NET 8)
* C#
* OpenAI API
* EPPlus / ClosedXML (Excel Processing)
* Chart.js
* Bootstrap 5
* Dependency Injection
* Logging Frameworks