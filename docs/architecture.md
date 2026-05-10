# Arquitetura e Regras de Negócio

## 1. Domínio: Cálculo de Custo de Impressão

O custo total de um Print Job (`TotalCost`) é uma composição do tempo computado de operação do hardware e do custo fracionado do polímero consumido, acrescido das taxas de depreciação e operação.

**Fórmula Matemática Base:**
`TotalCost = (FilamentWeightInGrams * CostPerGram) + (MachineTimeInHours * MachineHourlyRate) + SetupFee`

**Dicionário de Variáveis:**
*   `FilamentWeightInGrams`: Massa total consumida no G-Code (inclui estrutura de suporte, purgas e saias).
*   `CostPerGram`: Preço de aquisição do spool de filamento dividido por sua massa líquida nominal.
*   `MachineTimeInHours`: Estimativa primária de tempo de impressão gerada pelo motor de fatiamento.
*   `MachineHourlyRate`: Taxa que encapsula depreciação do hardware, consumo elétrico (cama aquecida, hotend e motores) e provisão de manutenção.
*   `SetupFee`: Custo fixo atrelado ao trabalho humano (preparação de fatiamento, aplicação de adesivo na mesa, remoção de suportes).

## 2. Modelagem Relacional (PostgreSQL)

O esquema atende à 3ª Forma Normal (3NF). O EF Core deve ser configurado para gerar esta exata topologia de banco de dados.

### Tabela: Machines
| Coluna | Tipo SQL | Restrições | Descrição |
| :--- | :--- | :--- | :--- |
| Id | UUID | PK | Identificador único |
| Name | VARCHAR(100) | NOT NULL | Identificação do equipamento |
| HourlyRate | DECIMAL(10,2) | NOT NULL | Custo operacional por hora |
| IsActive | BOOLEAN | NOT NULL, DEFAULT TRUE | Status da impressora |

### Tabela: Filaments
| Coluna | Tipo SQL | Restrições | Descrição |
| :--- | :--- | :--- | :--- |
| Id | UUID | PK | Identificador único |
| MaterialType | VARCHAR(50) | NOT NULL | Ex: PLA, PETG, ABS, TPU |
| Color | VARCHAR(50) | NOT NULL | Identificador visual |
| CostPerGram | DECIMAL(10,4) | NOT NULL | Divisão exata do custo do rolo |
| StockWeightInGrams | DECIMAL(10,2) | NOT NULL | Controle de estoque (baixado via triggers ou domain events) |

### Tabela: PrintJobs
| Coluna | Tipo SQL | Restrições | Descrição |
| :--- | :--- | :--- | :--- |
| Id | UUID | PK | Identificador único |
| MachineId | UUID | FK (Machines.Id) | Impressora alocada para o G-Code |
| FilamentId | UUID | FK (Filaments.Id) | Polímero alocado |
| Status | INT | NOT NULL | Enum (0: Pending, 1: Printing, 2: Completed, 3: Failed) |
| EstimatedTimeInHours | DECIMAL(8,2) | NOT NULL | Tempo computado pré-impressão |
| ConsumedWeightInGrams| DECIMAL(8,2) | NOT NULL | Gramas extraídas do estoque |
| TotalCalculatedCost | DECIMAL(10,2) | NOT NULL | Snapshot do custo (Evita re-cálculo se CostPerGram mudar) |
| CreatedAt | TIMESTAMPZ | NOT NULL | Data e hora em UTC |

### Estratégia de Índices (SARGability)
Para evitar Full Table Scans em endpoints de listagem e dashboards, as seguintes chaves serão indexadas:
*   `CREATE INDEX IX_PrintJobs_Status ON PrintJobs (Status);`
*   `CREATE INDEX IX_PrintJobs_MachineId_CreatedAt ON PrintJobs (MachineId, CreatedAt DESC);`
*   `CREATE INDEX IX_Filaments_MaterialType ON Filaments (MaterialType);`