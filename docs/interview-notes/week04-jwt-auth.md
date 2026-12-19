# Week 4: JWT, identity and secrets

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.
**Technical terms** are the words to use in interviews. *Analogies* are only for remembering.

---

## The two simple rules (read this first)

1. **Your API, your lock.** Whoever calls it must show what you asked for: a **person** brings a **JWT** (from Entra ID); an **app** brings a **key or token you issued**.
2. **Their API, their key.** When you call someone else's API, keep the credential they gave you in **Key Vault** and send it with each call.

*Analogy:* your house, your lock; their house, their key. **The owner of an API decides how callers authenticate; the caller follows.**

---

## 1. What a JWT is

**One line:** After login, the server gives a signed token that the client sends on every request as `Authorization: Bearer <token>`, so the API knows who the caller is without storing a session.

**Must-say words:** JSON Web Token · Bearer token · stateless · scales across servers · short-lived · refresh token · can't be revoked by default

*Analogy:* a boarding pass, checked at the gate without calling the counter.

**Key points:**
- **Stateless:** the server stores nothing, so any server can check the token.
- **Bearer:** whoever holds it gets in, so HTTPS only and keep it secret.
- **A stolen JWT can't be rejected immediately by default** (the API stores nothing; it only checks the signature and expiry). So: short expiry (15–60 min) + **refresh tokens** that can be revoked; a deny-list only if really needed.

## 2. The 3 parts

**One line:** `header.payload.signature`: the header names the algorithm, the payload holds the claims, and the signature proves nobody changed them.

**Must-say words:** claims · `sub` · `role` · `exp` · `iss` · `aud` · Base64Url-encoded, NOT encrypted · HS256 (shared secret) · RS256 (private key signs, public key checks)

*Analogy:* a boarding pass with a hologram: anyone can read it, nobody can change it.

**Key points:**
- The payload is only **encoded**, so **anyone holding the token can READ it**. Only the user ID and roles go in, never salary, personal data or secrets.
- The **signature stops tampering**: any change breaks it and the API rejects the token. (So the risk with sensitive data in the payload is **reading**, not tampering.)

## 3. How the API checks it

**One line:** JWT bearer authentication reads the token and checks the signature, lifetime, issuer and audience; if all pass, the claims become `HttpContext.User`.

**Must-say words:** `AddJwtBearer` · Authority · Audience · signature / lifetime / issuer / audience · `UseAuthentication` before `UseAuthorization` · `[Authorize(Roles = "...")]` · 401 vs 403

    builder.Services.AddAuthentication()
        .AddJwtBearer(o =>
        {
            o.Authority = "https://login.microsoftonline.com/<tenant>/v2.0";   // the issuer
            o.Audience  = "api://workforce-api";                               // this API
        });
    app.UseAuthentication();
    app.UseAuthorization();

**Results:** no token, invalid or **expired** → **401** (not authenticated); valid token but missing role → **403**.

**Gotchas:**
- The signing **secret in appsettings** → anyone with the repo can create valid tokens.
- Validation switched off "for testing" (`ValidateLifetime = false`) and never switched back.
- Very long expiry → a stolen token works for days.

## 4. Entra ID, Key Vault, API keys

| Term | One line |
|-|-|
| **Entra ID** (formerly Azure AD) | The **identity provider**: does the login, MFA and single sign-on, and **creates and signs** the tokens. Our API never sees passwords and never holds a signing secret; it only checks tokens with Entra's **public key** |
| **Azure Key Vault** | The **locker** for the app's own secrets: connection strings, API keys, certificates |
| **Managed identity** | How the app proves itself (through Entra ID) to Key Vault, with no password |
| **API key** | A long-lived secret identifying an **application**, not a user; a secret, so Key Vault + rotation (primary/secondary keys) |
| **API provider vs identity provider** | The owner of an API you call (gives API keys) vs the login service (gives tokens) |
| **User passwords** | A **salted hash** in the app's database (ASP.NET Core Identity), or only at Entra ID / Google. Never in Key Vault, never plain text |

*Analogies:* Entra ID = the passport office / ID card office · Key Vault = the bank locker · API key = a company's access card.

**Calling a third-party API:** the API key goes in **your** Key Vault (e.g. `PayrollApi--ApiKey`, where `--` means `:`), read through the Options pattern, added as a header on a typed HttpClient.

**If you own the API and others call it:** external partners → **Azure API Management** subscription keys; internal apps → **Entra ID** tokens (client credentials); a tiny tool → a self-built key (secure random, stored hashed).

**Awareness only:** ASP.NET Core Identity (built in + the `Microsoft.AspNetCore.Identity.EntityFrameworkCore` package; `MapIdentityApi` for APIs) · salting and hashing algorithms · APIM details · client credentials flow (Tue 22, OAuth2).

---

**Interview question:** "How do you secure your APIs?"
**Also asked as:** "How does JWT authentication work?" · "401 vs 403?" · "What's inside a JWT?" · "Entra ID vs Key Vault?" · "API key vs JWT?" · "Where do you store secrets?" (EY question bank: "API security using JWT or OAuth2")

**30-sec answer:**
> Users log in through Entra ID, which issues a short-lived signed JWT. The API validates the signature, expiry, issuer and audience on every request: an invalid or expired token gets a 401, a valid token without the right role gets a 403. The payload is readable, so it only carries the user ID and roles. Our API never holds a signing secret; Entra ID signs and we only check. Our own secrets, like connection strings and third-party API keys, live in Key Vault, accessed with a managed identity.

**Lead angle:**
- *Team rules:* no secrets in code or config; minimum claims in tokens; short expiry; never disable validation; use an identity provider instead of building login.
- *Production symptoms:* everyone gets 401 → middleware order or a wrong audience/issuer; forged tokens accepted → validation disabled or a leaked signing key; a leaked API key in Git → rotate it immediately.

**Next:** OAuth2 / OIDC + authorization policies (Tue 22) · JWT capstone in the Workforce API (Thu 24).
