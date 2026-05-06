-- 1. Atualização da tabela de Serviços para suportar impostos dinâmicos
DO $$ 
BEGIN 
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='servicos' AND column_name='percentual_imposto') THEN
        ALTER TABLE servicos ADD COLUMN percentual_imposto DECIMAL(5,2) DEFAULT 0 NOT NULL;
    END IF;
END $$;

-- 2. Atualização da tabela de Ordens de Serviço para Concorrência Otimista
DO $$ 
BEGIN 
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='ordens_servico' AND column_name='versao') THEN
        ALTER TABLE ordens_servico ADD COLUMN versao INTEGER DEFAULT 1 NOT NULL;
    END IF;
END $$;

-- 3. Atualização dos Itens da OS para gravar o histórico do imposto no momento da venda
DO $$ 
BEGIN 
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='ordens_servico_itens' AND column_name='percentual_imposto_aplicado') THEN
        ALTER TABLE ordens_servico_itens ADD COLUMN percentual_imposto_aplicado DECIMAL(5,2) DEFAULT 0 NOT NULL;
    END IF;
    
    -- Ajuste de nome de coluna caso esteja diferente do mapeado no repositório
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='ordens_servico_itens' AND column_name='valor_unitario') THEN
        ALTER TABLE ordens_servico_itens RENAME COLUMN preco_unitario TO valor_unitario;
    END IF;
END $$;

-- Comentários para documentação do BD
COMMENT ON COLUMN servicos.percentual_imposto IS 'Percentual de imposto padrão do serviço (0 a 100)';
COMMENT ON COLUMN ordens_servico.versao IS 'Controle de concorrência otimista (incrementado a cada update)';
COMMENT ON COLUMN ordens_servico_itens.percentual_imposto_aplicado IS 'Alíquota de imposto aplicada no momento do fechamento da OS';