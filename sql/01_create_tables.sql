-- sql/01_create_tables.sql

CREATE TABLE clientes (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    documento VARCHAR(20) UNIQUE NOT NULL,
    tipo VARCHAR(10) CHECK (tipo IN ('Fisica', 'Juridica')),
    email VARCHAR(100),
    telefone VARCHAR(20),
    data_cadastro TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ativo BOOLEAN DEFAULT TRUE
);

CREATE TABLE servicos (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    valor_base DECIMAL(18,2) NOT NULL CHECK (valor_base > 0),
    percentual_imposto DECIMAL(5,2) NOT NULL CHECK (percentual_imposto BETWEEN 0 AND 100),
    ativo BOOLEAN DEFAULT TRUE
);

CREATE TABLE ordens_servico (
    id SERIAL PRIMARY KEY,
    cliente_id INTEGER REFERENCES clientes(id),
    data_abertura TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    data_conclusao TIMESTAMP,
    status VARCHAR(20) NOT NULL,
    observacao TEXT,
    valor_total DECIMAL(18,2) DEFAULT 0,
    versao INTEGER DEFAULT 1 -- Para controle de concorrência adicional se necessário
);

CREATE TABLE ordens_servico_itens (
    id SERIAL PRIMARY KEY,
    ordem_servico_id INTEGER REFERENCES ordens_servico(id) ON DELETE CASCADE,
    servico_id INTEGER REFERENCES servicos(id),
    quantidade DECIMAL(10,2) NOT NULL,
    valor_unitario DECIMAL(18,2) NOT NULL,
    percentual_imposto_aplicado DECIMAL(5,2) NOT NULL,
    valor_total_item DECIMAL(18,2) NOT NULL
);

CREATE TABLE auditoria (
    id SERIAL PRIMARY KEY,
    entidade VARCHAR(50),
    id_registro INTEGER,
    operacao VARCHAR(20),
    data_hora TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    usuario VARCHAR(50),
    snapshot_json JSONB
);

-- Índices solicitados para performance
CREATE INDEX idx_clientes_documento ON clientes(documento);
CREATE INDEX idx_os_data_abertura ON ordens_servico(data_abertura);
CREATE INDEX idx_os_status ON ordens_servico(status);
CREATE INDEX idx_os_cliente_id ON ordens_servico(cliente_id);