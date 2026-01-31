# Free LLM APIs for Development

*Last updated: January 2026*

This document catalogs free LLM API providers available for development use, organized by reliability and limits.

## Quick Comparison

| Provider | Best Models | Daily Limits | Speed | Credit Card |
|----------|-------------|--------------|-------|-------------|
| **Groq** | Llama 3.3 70B, DeepSeek R1 | 14,400 req, 500K tokens | 300+ tok/s | No |
| **Google AI Studio** | Gemini 2.5 Flash/Pro | 1000 req, 250K TPM | Good | No |
| **Cerebras** | Llama 3.1 70B | 1M tokens, 30 RPM | 450-1800 tok/s | No |
| **SambaNova** | DeepSeek R1, Llama 4 | Free tier | 200-600 tok/s | No |
| **Cloudflare Workers AI** | DeepSeek-R1-Qwen-32B | Included in free tier | Serverless | No |
| **OpenRouter** | 300+ models | 50 req/day free | Varies | No |

---

## Tier 1: Best Free Options

### Groq

**Fastest inference available** - 300+ tokens/second on 70B models.

| Model | Requests/Day | Tokens/Day | Context |
|-------|--------------|------------|---------|
| Llama 3.3 70B | 14,400 | 500,000 | 128K |
| DeepSeek R1 Distill 70B | 14,400 | 500,000 | 128K |
| Mixtral 8x7B | 14,400 | 500,000 | 32K |

**Endpoint**: `https://api.groq.com/openai/v1/chat/completions`

```bash
curl -X POST "https://api.groq.com/openai/v1/chat/completions" \
  -H "Authorization: Bearer $GROQ_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "model": "llama-3.3-70b-versatile",
    "messages": [{"role": "user", "content": "Hello"}]
  }'
```

**Links**: [Console](https://console.groq.com) | [Pricing](https://groq.com/pricing) | [Docs](https://console.groq.com/docs)

---

### Google AI Studio

**Best context window** - Up to 1M tokens with Gemini 2.5.

| Model | RPM | TPM | RPD |
|-------|-----|-----|-----|
| Gemini 2.5 Flash | 15 | 250,000 | 1,000 |
| Gemini 2.5 Pro | 5 | 250,000 | 100 |
| Gemini 1.5 Flash | 15 | 1,000,000 | 1,500 |

**Endpoint**: `https://generativelanguage.googleapis.com/v1beta/models`

```bash
curl "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=$GOOGLE_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"contents":[{"parts":[{"text":"Hello"}]}]}'
```

**Links**: [AI Studio](https://aistudio.google.com) | [Rate Limits](https://ai.google.dev/gemini-api/docs/rate-limits) | [Models](https://ai.google.dev/gemini-api/docs/models)

---

### Cerebras

**Fastest raw inference** - 450-1800 tokens/second, 20x faster than NVIDIA GPUs.

| Limit Type | Value |
|------------|-------|
| Tokens/day | 1,000,000 |
| Requests/minute | 30 |
| Tokens/request | 8,192 |

**Models**: Llama 3.1 8B, Llama 3.1 70B, Qwen 2.5 series

**Endpoint**: `https://api.cerebras.ai/v1/chat/completions` (OpenAI-compatible)

```bash
curl -X POST "https://api.cerebras.ai/v1/chat/completions" \
  -H "Authorization: Bearer $CEREBRAS_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "model": "llama3.1-70b",
    "messages": [{"role": "user", "content": "Hello"}]
  }'
```

**Links**: [Console](https://cloud.cerebras.ai) | [Docs](https://inference-docs.cerebras.ai/introduction)

---

### SambaNova

**Largest free models** - DeepSeek R1 and Llama 4 405B available.

| Model | Speed |
|-------|-------|
| DeepSeek R1 | 200 tok/s |
| Llama 4 Maverick | 400 tok/s |
| Llama 3.3 70B | 600 tok/s |

**Endpoint**: `https://api.sambanova.ai/v1/chat/completions` (OpenAI-compatible)

```bash
curl -X POST "https://api.sambanova.ai/v1/chat/completions" \
  -H "Authorization: Bearer $SAMBANOVA_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "model": "DeepSeek-R1",
    "messages": [{"role": "user", "content": "Hello"}]
  }'
```

**Links**: [Cloud](https://cloud.sambanova.ai) | [Home](https://sambanova.ai)

---

### Cloudflare Workers AI

**Serverless deployment** - No infrastructure to manage.

**Free Tier Models**:
- DeepSeek-R1-Distill-Qwen-32B
- Llama 3.2 (1B, 3B, 11B Vision)
- Qwen 2.5 Coder 32B
- Mistral 7B

**Endpoint**: `https://api.cloudflare.com/client/v4/accounts/{account_id}/ai/run`

```bash
curl -X POST "https://api.cloudflare.com/client/v4/accounts/$CF_ACCOUNT_ID/ai/run/@cf/deepseek-ai/deepseek-r1-distill-qwen-32b" \
  -H "Authorization: Bearer $CF_API_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"messages": [{"role": "user", "content": "Hello"}]}'
```

**Links**: [Workers AI](https://developers.cloudflare.com/workers-ai) | [Models](https://developers.cloudflare.com/workers-ai/models)

---

## Tier 2: Aggregators & Routers

### OpenRouter

**Single API for 300+ models** - Route to any provider.

| Tier | Requests/Day | Notes |
|------|--------------|-------|
| Free | 50 | Limited free models |
| $10 purchase | 1000 | Access to all free models |

**Free Models Include**: DeepSeek R1 (free), Qwen 2.5 72B, Gemma 2 27B, Llama 3.2 series

**Endpoint**: `https://openrouter.ai/api/v1/chat/completions` (OpenAI-compatible)

```bash
curl -X POST "https://openrouter.ai/api/v1/chat/completions" \
  -H "Authorization: Bearer $OPENROUTER_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "model": "deepseek/deepseek-r1:free",
    "messages": [{"role": "user", "content": "Hello"}]
  }'
```

**Links**: [OpenRouter](https://openrouter.ai) | [Free Models](https://openrouter.ai/collections/free-models)

---

### Hugging Face Inference API

**Largest model variety** - 300+ models under 10GB.

| Tier | Cost | Notes |
|------|------|-------|
| Free | $0.10/month credits | Community models |
| Pro | $9/month | Faster, dedicated |

**Endpoint**: `https://api-inference.huggingface.co/models/{model_id}`

```bash
curl -X POST "https://api-inference.huggingface.co/models/meta-llama/Llama-3.2-3B-Instruct" \
  -H "Authorization: Bearer $HF_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"inputs": "Hello, how are you?"}'
```

**Links**: [Inference API](https://huggingface.co/inference-api) | [Models](https://huggingface.co/models)

---

## Tier 3: Currently Free (Limited Time)

### OpenCode

Collecting user feedback - free during this period.

| Model | Benchmark Performance |
|-------|----------------------|
| GLM-4.7 | 89% coding, 95% reasoning |
| Grok Code Fast 1 | Good for code |
| MiniMax M2.1 | $0.15 vs $2+ for same tasks |

**Links**: [OpenCode](https://opencode.ai)

---

## Tier 4: Trial Credits

| Provider | Credits | Duration | Models |
|----------|---------|----------|--------|
| **Together AI** | $25 | One-time | Llama 4 Scout, 100+ models |
| **Fireworks** | $1 | One-time | Various |
| **Baseten** | $30 | One-time | Various |
| **Nebius** | $1 | One-time | Various |
| **AI21** | $10 | 3 months | Jamba |
| **Mistral** | 1B tokens/mo | Ongoing | Mistral models (opt-in training) |

---

## Tier 5: Self-Hosted (Free Forever)

### Ollama

Run models locally with simple CLI.

```bash
# Install
curl -fsSL https://ollama.com/install.sh | sh

# Run a model
ollama run llama3.3

# API endpoint (OpenAI-compatible)
curl http://localhost:11434/v1/chat/completions \
  -H "Content-Type: application/json" \
  -d '{"model": "llama3.3", "messages": [{"role": "user", "content": "Hello"}]}'
```

**Popular Models**: Llama 3.3, DeepSeek R1, Qwen 2.5, Mistral, Phi-4

**Links**: [Ollama](https://ollama.com) | [Models](https://ollama.com/library)

---

### vLLM

High-performance serving for production.

```bash
# Install
pip install vllm

# Serve a model
vllm serve meta-llama/Llama-3.3-70B-Instruct

# Achieves ~50 tok/s on 70B models with proper hardware
```

**Links**: [vLLM](https://docs.vllm.ai)

---

### AnythingLLM

All-in-one local AI application with UI.

**Features**: RAG, multiple LLM backends, document ingestion, agents

**Links**: [AnythingLLM](https://anythingllm.com)

---

## Best Models by Use Case

### Coding
1. **GLM-4.7** - 89% on coding benchmarks
2. **MiniMax M2.1** - Cost-efficient, strong performance
3. **DeepSeek V3** - Excellent code understanding
4. **Qwen 2.5 Coder 32B** - Specialized for code

### Reasoning
1. **GLM-4.7** - 95% on reasoning benchmarks
2. **DeepSeek R1** - Matches OpenAI o1
3. **Gemini 2.5 Pro** - Strong analytical capabilities

### Long Context
1. **Llama 4 Scout** - 10M token context
2. **Gemini 2.5** - 1M token context
3. **Claude (paid)** - 200K context

### Speed (tokens/second)
1. **Cerebras** - 450-1800 tok/s
2. **Groq** - 300+ tok/s
3. **SambaNova** - 200-600 tok/s

### Cost Efficiency
1. **MiniMax M2.1** - $0.15 vs $2+ for equivalent tasks
2. **DeepSeek R1 (free via OpenRouter)** - Zero cost
3. **Groq** - Free tier with high limits

---

## Integration Notes

### OpenAI SDK Compatibility

Most providers support the OpenAI API format. Example with Python:

```python
from openai import OpenAI

# Groq
client = OpenAI(base_url="https://api.groq.com/openai/v1", api_key="...")

# Cerebras
client = OpenAI(base_url="https://api.cerebras.ai/v1", api_key="...")

# SambaNova
client = OpenAI(base_url="https://api.sambanova.ai/v1", api_key="...")

# OpenRouter
client = OpenAI(base_url="https://openrouter.ai/api/v1", api_key="...")

# Ollama (local)
client = OpenAI(base_url="http://localhost:11434/v1", api_key="ollama")

# Same code works for all
response = client.chat.completions.create(
    model="llama-3.3-70b-versatile",  # model name varies by provider
    messages=[{"role": "user", "content": "Hello"}]
)
```

### Environment Variables

```bash
# Add to .env or shell profile
export GROQ_API_KEY="gsk_..."
export GOOGLE_API_KEY="AIza..."
export CEREBRAS_API_KEY="..."
export SAMBANOVA_API_KEY="..."
export OPENROUTER_API_KEY="sk-or-..."
export HF_TOKEN="hf_..."
export CF_API_TOKEN="..."
export CF_ACCOUNT_ID="..."
```

---

## Sources

- [Analytics Vidhya: 15 Free LLM APIs (2026)](https://www.analyticsvidhya.com/blog/2026/01/top-free-llm-apis/)
- [GitHub: free-llm-api-resources](https://github.com/cheahjs/free-llm-api-resources)
- [OpenRouter Free Models](https://openrouter.ai/collections/free-models)
- [Google AI Studio Rate Limits](https://ai.google.dev/gemini-api/docs/rate-limits)
- [Groq Pricing](https://groq.com/pricing)
- [Cloudflare Workers AI Models](https://developers.cloudflare.com/workers-ai/models/)
- [Cerebras Inference Docs](https://inference-docs.cerebras.ai/introduction)
- [SambaNova Cloud](https://sambanova.ai/)
