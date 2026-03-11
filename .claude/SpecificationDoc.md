# Piped Finance – Detailed Functional Specification (MVP)

---

## Module 1: Onboarding

### Retail Investor (Self-Service)

**Entry Point**  
Tenant-specific URL (e.g. `etfsa.pipedfinance.com`)

**Steps**
1. Investor visits tenant URL.
2. Registers with username, password, and MFA.
3. Completes KYC/FICA workflow:
   - Biometric verification (face match, liveness)
   - PEP / sanctions screening
   - Bank account verification (real-time)
4. Platform creates investor account.
5. Investor is auto-linked to a pre-defined advisor for the tenant (configured by tenant admin).
6. Platform interacts with TAU:
   - Creates investor record
   - Links advisor for compliance and fee setup

**Post-Onboarding**
- Investor gains access to Retail Dashboard
- Investor can transact immediately

---

### Advisor Client

**Entry Point**  
Advisor initiates engagement.

**Steps**
1. Advisor logs into Advisor Portal.
2. Advisor creates plan and quote:
   - Portfolio types
   - Fees
3. Advisor sends quote to client (secure link / email).
4. Client reviews and accepts quote via OTP.
5. Platform triggers onboarding:
   - Client completes KYC/FICA workflow (same as retail investor)
6. Platform interacts with TAU:
   - Creates investor record
   - Sets up portfolios per accepted plan
   - Executes initial transactions

**Post-Onboarding**
- Client accesses Retail Dashboard
- Advisor manages client via Advisor Portal

---

## Module 2: Transactions

### Supported Types
- Buy (once-off, recurring)
- Sell (once-off, recurring)
- Switch (atomic execution)

### Execution
- TAU handles validation, scheduling, and settlement
- Piped Finance sends instructions via TAU API
- Status updates displayed in dashboards

### Two-Step Verification
- Optional for advisor-initiated transactions
- Client approves via OTP

### Recurring Transactions
- Managed entirely by TAU
- No scheduler in Piped Finance

---

## Module 3: Dashboards

### Retail Investor Dashboard
- Portfolio selection:
  - Discretionary
  - Tax-free
  - Retirement
- Performance graphs:
  - Time-weighted returns
  - Money-weighted returns
- Drill-down into individual investments
- Transaction history and status
- Reporting access:
  - Portfolio reports
  - Tax statements

### Advisor Dashboard
- Aggregated AUM metrics
- Drill-down by portfolio type and client
- Capabilities:
  - Create plans and quotes
  - Transact on behalf of clients
  - Generate fee statements
  - Generate portfolio reports

---

## Module 4: Reporting

### Retail Investor
- Portfolio reports
- Tax statements (IT3b, IT3c from TAU)

### Advisor
- Client portfolio reports
- Fee statements (from TAU)

### MVP Limitation
- No bulk downloads
- Future phase may enable automated distribution

---

## Module 5: Feature Toggles (Per Tenant)

- Enable / disable minor accounts
- Enable / disable recurring transactions
- Enable / disable switch transactions
- Enable / disable advisor planning & quoting
- Enable / disable reporting modules
- Enable / disable branding customization
- Enable / disable Reg 28 compliance enforcement
- Enable / disable two-step transaction verification

---

## Module 6: Non-Functional Requirements

### Security
- MFA for all users
- Encryption at rest and in transit
- POPIA & GDPR compliance

### Performance
- Up to 5,000 transactions per day

### Scalability
- MVP:
  - 5 tenants
  - 50 advisors
  - 10,000 investors

### Availability
- SLA: 99.9% uptime

### UX
- Responsive design (mobile & desktop)

### Compliance
- POPIA
- GDPR
- Reg 28 enforced

---

## MVP vs Future Scope

### MVP Excludes
- Benchmark comparisons
- Bulk downloads
- Advanced retirement planning tools
- Multi-tenant user support

### Future Scope Includes
- Full theme engine
- Automated statement distribution
- Enhanced analytics

---

# Piped Finance – Architecture Overview (MVP)

---

## 1. High-Level Architecture Components

### Presentation Layer
- Retail Investor Portal (tenant-specific URL, responsive)
- Advisor Portal (planning, quoting, transactions, reporting)
- Tenant Admin Portal (branding, advisors, feature toggles)
- Platform Admin Portal (tenant onboarding, global settings)

### Application Layer

#### Onboarding Module
- Self-service registration (retail investors)
- Advisor-driven onboarding (advisor clients)
- KYC/FICA integration:
  - Biometric
  - PEP / sanctions

#### Planning & Quoting Module
- Advisor plan creation
- Quote acceptance workflow (OTP verification)

#### Transaction Module
- Buy / Sell / Switch instructions
- Optional two-step verification
- TAU API integration

#### Dashboard Module
- Retail dashboard:
  - Portfolio view
  - Performance graphs
- Advisor dashboard:
  - AUM metrics
  - Client drill-down

#### Reporting Module
- Portfolio reports
- Tax statements (IT3b, IT3c from TAU)
- Fee statements (from TAU)

---

### Integration Layer

#### TAU API
- Investor creation
- Portfolio setup
- Transaction execution
- Reporting data (tax statements, holdings)

#### KYC/FICA Provider API
- Biometric verification
- PEP / sanctions screening
- Bank account verification

---

### Data Layer

- **Shared Database**
  - Transactions
  - Configurations
  - Tenant ID tagging

- **Tenant-Specific Database**
  - Encrypted client data

- **Catalog Database**
  - Investment instruments
  - ETFs, Unit Trusts, Model Portfolios
  - Synced with TAU

---

## 2. Key Architectural Principles

### Multi-Tenancy
- Tenant isolation
- Shared codebase
- Branding overrides
- Feature toggles per tenant

### Security
- MFA for all users
- Encryption at rest and in transit
- POPIA & GDPR compliance

### Compliance
- Reg 28 enforcement
- KYC/FICA embedded in onboarding

### Scalability
- MVP targets:
  - 5 tenants
  - 50 advisors
  - 10,000 investors
- Modular design

### Resilience
- TAU API retry and error handling
- Audit trails for:
  - Quote acceptance
  - Transactions

---

## 3. Data Flow Summary

### Retail Investor Flow
Tenant URL → Onboarding → KYC/FICA → Auto-link advisor →  
TAU investor creation → Dashboard → Transactions →  
TAU execution → Reporting

### Advisor Client Flow
Advisor Portal → Plan & Quote → Client acceptance →  
Onboarding → KYC/FICA → TAU investor creation & portfolio setup →  
Dashboard access → Advisor management

---

## 4. Integration Points

### TAU API
- REST endpoints for:
  - Investor creation
  - Portfolio setup
  - Transaction execution
  - Reporting

### KYC/FICA Provider API
- REST endpoints for:
  - Identity verification
  - Biometric checks
  - PEP / sanctions
  - Bank account validation

---

## 5. Feature Toggles (Tenant Level)

- Minor accounts
- Recurring transactions
- Switch transactions
- Advisor planning & quoting
- Reporting modules
- Branding customization
- Reg 28 compliance enforcement
- Two-step transaction verification

---

# Onboarding Workflows (Clarified)

---

## Workflow 1: Retail Investor (Self-Service)

**Characteristics**
- Fully autonomous onboarding
- Advisor is pre-linked (no selection by investor)

**Steps**
1. Retail investor visits tenant-specific URL.
2. Self-service registration.
3. KYC/FICA workflow:
   - Biometric verification
   - PEP / sanctions screening
   - Bank account verification
4. Investor account created.
5. Auto-link to tenant’s pre-configured advisor.
6. TAU interaction:
   - Investor record creation
   - Advisor linkage
7. Dashboard access:
   - Portfolio views
   - Performance graphs
8. Transactions:
   - Buy / Sell / Switch
9. Reporting:
   - Portfolio reports
   - IT3b / IT3c tax statements

---

## Workflow 2: Client of an Advisor

**Characteristics**
- Advisor-driven onboarding
- Client only engages after quote acceptance

**Steps**
1. Advisor logs into Advisor Portal.
2. Advisor creates plan:
   - Portfolio types
   - Needs analysis
   - Fee structure
3. Advisor converts plan into quote.
4. Quote sent to client.
5. Client accepts quote via OTP.
6. Platform triggers onboarding.
7. Client completes KYC/FICA.
8. TAU interaction:
   - Investor creation
   - Portfolio setup
   - Initial transactions
9. Post-onboarding:
   - Client accesses Retail Portal
   - Advisor manages client via Advisor Portal

---

## Key Differences

- **Retail Investor**: Autonomous onboarding and transacting
- **Advisor Client**: Advisor-led onboarding; client engages post-quote

## Workflow 1: Retail Investor (Self-Service, Tenant-Specific)

sequenceDiagram
    participant RI as Retail Investor
    participant PF as Piped Finance
    participant TAU as TAU

    RI->>PF: Visit tenant-specific URL
    PF->>PF: Validate tenant
    RI->>PF: Self-service signup
    PF->>PF: Initiate KYC/FICA
    RI->>PF: Complete biometric, PEP, bank checks
    PF->>PF: Create investor account
    PF->>PF: Auto-link pre-configured advisor
    PF->>TAU: Create investor record + advisor link
    PF-->>RI: Grant dashboard access
    RI->>PF: Submit Buy/Sell/Switch transaction
    PF->>TAU: Send transaction instruction
    TAU-->>PF: Execution status
    PF-->>RI: Display transaction status
    RI->>PF: Request portfolio / tax reports
    PF->>TAU: Fetch IT3b / IT3c and portfolio data
    TAU-->>PF: Report data
    PF-->>RI: Display reports


## Workflow 2: Client of an Advisor

sequenceDiagram
    participant A as Advisor
    participant C as Client
    participant PF as Piped Finance
    participant TAU as TAU

    A->>PF: Log into Advisor Portal
    A->>PF: Create plan & quote
    A->>PF: Send quote to client
    C->>PF: Review quote
    C->>PF: Accept quote (OTP verification)
    PF->>PF: Trigger onboarding workflow
    C->>PF: Complete KYC/FICA (biometric, PEP, bank)
    PF->>PF: Create client account
    PF->>TAU: Create investor record
    PF->>TAU: Set up portfolios per plan
    PF->>TAU: Execute initial transactions
    TAU-->>PF: Confirmation & status
    PF-->>C: Grant Retail Portal access
    PF-->>A: Enable client management (AUM, transactions, reports)
