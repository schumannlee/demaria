# Cria o diretório de scripts se não existir
New-Item -ItemType Directory -Force -Path "sql"

$path = "sql/01_create_tables.sql"
$content = @"
-- Tabela de Clientes
CREATE TABLE IF NOT EXISTS clientes (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    documento VARCHAR(20) NOT NULL UNIQUE,
    tipo VARCHAR(20) NOT NULL, -- 'Fisica' ou 'Juridica'
    email VARCHAR(100),
    telefone VARCHAR(20),
    data_cadastro TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ativo BOOLEAN DEFAULT TRUE
);

-- Tabela de Serviços
CREATE TABLE IF NOT EXISTS servicos (
    id SERIAL PRIMARY KEY,
    descricao VARCHAR(200) NOT NULL,
    valor_base DECIMAL(10,2) NOT NULL,
    ativo BOOLEAN DEFAULT TRUE
);

-- Tabela de Ordens de Serviço (Capa)
CREATE TABLE IF NOT EXISTS ordens_servico (
    id SERIAL PRIMARY KEY,
    cliente_id INTEGER REFERENCES clientes(id),
    status VARCHAR(20) NOT NULL,
    observacao TEXT,
    valor_total DECIMAL(10,2) NOT NULL,
    data_abertura TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    versao INTEGER DEFAULT 1
);

-- Tabela de Itens da OS
CREATE TABLE IF NOT EXISTS ordens_servico_itens (
    id SERIAL PRIMARY KEY,
    ordem_servico_id INTEGER REFERENCES ordens_servico(id) ON DELETE CASCADE,
    servico_id INTEGER REFERENCES servicos(id),
    quantidade DECIMAL(10,2) NOT NULL,
    valor_unitario DECIMAL(10,2) NOT NULL,
    percentual_imposto_aplicado DECIMAL(5,2) NOT NULL,
    valor_total_item DECIMAL(10,2) NOT NULL
);

-- Tabela de Auditoria (Essencial para o OrdemServicoRepository)
CREATE TABLE IF NOT EXISTS auditoria (
    id SERIAL PRIMARY KEY,
    data_evento TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    entidade VARCHAR(50) NOT NULL,
    id_registro INTEGER NOT NULL,
    operacao VARCHAR(20) NOT NULL,
    usuario VARCHAR(50) NOT NULL,
    snapshot_json JSONB NOT NULL
);

-- Inserção de serviços básicos para teste
INSERT INTO servicos (descricao, valor_base) VALUES ('Formatação de PC', 150.00) ON CONFLICT DO NOTHING;
INSERT INTO servicos (descricao, valor_base) VALUES ('Limpeza Preventiva', 80.00) ON CONFLICT DO NOTHING;
INSERT INTO servicos (descricao, valor_base) VALUES ('Troca de Tela Notebook', 450.00) ON CONFLICT DO NOTHING;
"@

Set-Content -Path $path -Value $content -Encoding utf8