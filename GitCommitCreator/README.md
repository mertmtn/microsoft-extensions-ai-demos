# GitCommitCreator

A console application that helps developers write clear and concise Git commit messages using AI.

## Overview

GitCommitCreator is an AI-powered assistant that generates professional Git commit messages based on your description of changes. It uses Microsoft.Extensions.AI with OpenAI's GPT-4o-mini model to create meaningful commit messages following best practices.

## Features

- **AI-Powered Commit Messages**: Generates clear, concise commit messages (max 75 characters)
- **Interactive Console**: Conversational interface for iterative refinement
- **Streaming Responses**: Real-time response streaming for better user experience
- **Context-Aware**: Maintains conversation history for follow-up refinements

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- OpenAI API Key

## Configuration

Before running the application, replace `"your_api_key"` in `Program.cs` with your actual OpenAI API key:

```csharp
IChatClient client = new ChatClient("gpt-4o-mini", "your_api_key").AsIChatClient();
```

## Usage

1. Run the application:
   ```bash
   dotnet run
   ```

2. Describe your changes when prompted:
   ```
   Question: Added user authentication feature with JWT tokens
   Answer : git commit -m "feat: add JWT-based user authentication"
   ```

3. If the generated message doesn't fit your needs, provide more details for refinement.

4. Type `q` to quit the application.

## Example

```
Commit Creator (type 'q' to quit)
Question: fixed a bug in the login form validation
Answer : git commit -m "fix: resolve login form validation issue"
If you do not like the answer please give extra details about your requests

Question: q
```

## Dependencies

| Package | Version |
|---------|---------|
| Microsoft.Extensions.AI | 10.2.0 |
| Microsoft.Extensions.AI.OpenAI | 10.2.0-preview.1.26063.2 |

## License

This project is part of the [microsoft-extensions-ai-demos](https://github.com/mertmtn/microsoft-extensions-ai-demos) repository.
