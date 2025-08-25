# Protótipo de Validação de Pedidos (Docker)

Projeto completo com **backend .NET 8 + SQLite** e **frontend Angular + Material**.  
Tudo roda em **containers Docker** via `docker compose`.

---

## 📸 Exemplo de tela (Frontend Angular)
![Gestão de Pedidos](00bc92fa-1b6d-4362-a724-cd3f867fe5bd.png)

A interface apresenta:
- Formulário com labels **Produto, Quantidade, Valor**
- Tabela com **ID, Produto, Qtd, Valor (em R$), Status**
- Coluna de **Valor** formatada no padrão brasileiro

---

## 🔄 Adaptações em relação ao desafio original

No enunciado original do exercício prático era pedido:
- **Backend Java + Drools** para aplicar regras de negócio  
- **Banco SQL Server** para persistência  

Para simplificar o ambiente e permitir rodar tudo com apenas **dois containers no Docker Compose**, foi feita a seguinte adaptação:

- Toda a lógica de **validação de regras de negócio** (desconto, risco alto, aprovado) foi movida para o arquivo **`PedidosController.cs`** no backend .NET (C#).  
- O **SQL Server** foi substituído por **SQLite**, eliminando a necessidade de rodar um container de banco de dados separado. O arquivo `pedidos.db` é criado automaticamente pelo Entity Framework Core ao subir o backend.

Assim, temos um ambiente minimalista e funcional, adequado para prototipagem rápida.

---

## 📦 Estrutura do Compose

O `docker-compose.yml` sobe **dois containers**:

1. **Backend (`pedidos-backend`)**
   - API REST em .NET 8
   - Usa Entity Framework Core com SQLite
   - Endpoints: `GET /api/pedidos` e `POST /api/pedidos`

2. **Frontend (`pedidos-frontend`)**
   - Aplicação Angular + Material
   - Compilada e servida por **Nginx**
   - Comunicação direta com o backend via HTTP

---

## 🚀 Como rodar

```bash
docker compose build --no-cache
docker compose up -d
```

- **Frontend (Angular):** http://localhost:4200  
- **API (ASP.NET + SQLite):** http://localhost:5000/api/pedidos

---

## 📜 Regras implementadas

- **Aprovado com Desconto**: `Quantidade >= 5` **e** `Valor >= 100` → aplica 10% de desconto  
- **Pendente – Risco Alto**: `Valor >= 500` (quando não aplicou desconto)  
- **Aprovado**: todos os demais casos

Essas regras podem ser visualizadas diretamente em **`backend/PedidosController.cs`**.

---

## 🧪 Exemplos de uso via cURL

```bash
# Pedido simples (Aprovado)
curl -X POST http://localhost:5000/api/pedidos -H "Content-Type: application/json" -d '{"produto":"Caneta","quantidade":2,"valor":50}'

# Pedido com desconto
curl -X POST http://localhost:5000/api/pedidos -H "Content-Type: application/json" -d '{"produto":"Caderno","quantidade":5,"valor":200}'

# Pedido de risco alto
curl -X POST http://localhost:5000/api/pedidos -H "Content-Type: application/json" -d '{"produto":"Notebook","quantidade":1,"valor":600}'

# Listar pedidos
curl http://localhost:5000/api/pedidos
```

---

## 📂 Estrutura resumida

```
prototipo-pedidos-full-angular-brl/
│── docker-compose.yml
│
├── backend/        # API .NET 8 com SQLite
│   ├── Program.cs
│   ├── Pedido.cs
│   ├── PedidosController.cs
│   └── ...
│
└── frontend/       # Angular + Material (servido via Nginx)
    ├── src/app/...
    └── Dockerfile
```

---

## 📜 Licença
Uso livre para demonstração/entrevista técnica.
