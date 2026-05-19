# API de Veículos

## Tema

Esta API permite gerenciar um cadastro de veículos.

## Tecnologias utilizadas

- C#
- ASP.NET Core Minimal API
- Entity Framework Core
- SQLite

## Como executar

```bash
dotnet run
```

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/` | Mensagem inicial |
| GET | `/status` | Status da API |
| GET | `/veiculos` | Lista todos os veículos |
| GET | `/veiculos/{id}` | Busca um veículo por ID |
| POST | `/veiculos` | Cadastra um veículo |
| PUT | `/veiculos/{id}` | Atualiza um veículo |
| DELETE | `/veiculos/{id}` | Remove um veículo |

## Exemplo de JSON

```json
{
  "modelo": "Civic Touring",
  "marca": "Honda",
  "preco": 135000.00,
  "disponivel": false,
  "dataCadastro": "2026-05-18T00:00:00"
}
```

## Vídeo explicativo

Link do vídeo: https://drive.google.com/file/d/1Ssatq31yWBazACUJoMPhd1zMZINJww7F/view?usp=drive_link