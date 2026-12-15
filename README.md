# 🔑 Key Generation Microservices

A simple, event-driven microservice demo built with **.NET 8** and **Apache Kafka**.
A user sends an HTTP request → a unique key (GUID) is generated → the key is published to Kafka → a background consumer picks it up and processes it.

---

## ✨ What It Does
┌─────────┐ POST /api/keys ┌──────────────────┐
│ Client │ ─────────────────▶ │ Producer (API) │
└─────────┘ └────────┬─────────┘
│ publish
▼
┌─────────────┐
│ Kafka │ topic: key-generation
└──────┬──────┘
│ consume
▼
┌──────────────────┐
│ Consumer (Worker)│
└──────────────────┘

text

- **Producer** – ASP.NET Core Web API that accepts a request, generates a GUID, and publishes it to Kafka.
- **Consumer** – A `BackgroundService` that subscribes to the topic and logs/processes every incoming key.
- **Contracts** – A shared library holding the message DTO used by both services.

---

## 🧰 Prerequisites

Make sure you have these installed:

| Tool | Version | Download |
|------|---------|----------|
| [.NET SDK](https://dotnet.microsoft.com/download) | 8.0 or later | dotnet.microsoft.com |
| [Docker Desktop](https://www.docker.com/products/docker-desktop/) | Latest | docker.com |
| [Git](https://git-scm.com/downloads) | Latest | git-scm.com |

> 💡 On Windows, install with `winget`:
> ```powershell
> winget install Microsoft.DotNet.SDK.8
> winget install Docker.DockerDesktop
> winget install Git.Git
> ```

---

## 🚀 Quick Start

**1. Clone the repository**
```bash
git clone https://github.com/YOUR-USERNAME/KeyGenerationMicroservices.git
cd KeyGenerationMicroservices
2. Start Kafka (in the background)

bash
docker-compose up -d
3. Run the Consumer (Terminal 1)

bash
dotnet run --project src/KeyGeneration.Consumer
4. Run the Producer (Terminal 2)

bash
dotnet run --project src/KeyGeneration.Producer
5. Send a request (Terminal 3)

bash
curl -X POST http://localhost:5000/api/keys
You'll get back something like:

json
{
  "key": "3f2b9a5c-1d8e-4c7a-9b6f-2e4d8c1a7f30",
  "generatedAtUtc": "2026-12-15T10:24:31.123Z",
  "requestedBy": "127.0.0.1"
}
Now look at the Consumer terminal — you'll see the same key logged, confirming the full round-trip works. 🎉
