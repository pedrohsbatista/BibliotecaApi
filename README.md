## ⚙️ Instalação e Configuração

Siga o passo a passo abaixo no terminal para rodar o projeto localmente:

### 1. Clonar o repositório

```
git clone https://github.com/pedrohsbatista/BibliotecaApi.git
cd BibliotecaApi

```

### 2. Configurar as variáveis de ambiente

Crie o arquivo `.env` a partir do arquivo de exemplo e abra-o para preencher as variáveis conforme o seu sistema operacional:

* **Windows (CMD / PowerShell):**

  ```
  copy .env.example .env
  start .env
  
  ```

* **Linux (Ubuntu/Debian):**

  ```
  cp .env.example .env
  xdg-open .env
  
  ```

* **macOS:**

  ```
  cp .env.example .env
  open .env
  
  ```

> **Dica de segurança:** Para preencher a chave secreta (`SECRET_KEY` ou equivalente) no arquivo `.env`, gere uma chave segura acessando o [RandomKeygen (Secret Key)](https://randomkeygen.com/secret-key) e cole o valor gerado no arquivo.

### 3. Subir a aplicação com Docker

Com o `.env` configurado e salvo, construa e inicie os contêineres:

```
docker compose up --build

```

## 👤 Credenciais de Acesso

Para testar os endpoints autenticados da aplicação, utilize o usuário padrão abaixo:

* **Email:** `teste@email.com`

* **Senha:** `123456`

## 🧪 Testando a API (Postman)

Dentro do projeto, na raiz do repositório, há uma coleção do Postman já exportada e pronta para uso:

* **Arquivo:** `BibliotecaApi.postman_collection.json`

Basta importar este arquivo diretamente no seu Postman para testar todas as rotas da API.

## ✅ Tarefas Realizadas (Features & Bugfixes)

Lista de funcionalidades implementadas e correções realizadas no projeto:

* \[x\] **FEATURE:** Validar CPF do usuário

* \[x\] **FEATURE:** Validar ISBN do livro

* \[x\] **BUG:** Corrigido cálculo que gerava multa mesmo quando o empréstimo era devolvido no prazo

* \[x\] **BUG:** Corrigida falha que permitia emprestar um livro que já estava emprestado

* \[x\] **FEATURE:** Listar todos os livros

* \[x\] **FEATURE:** Impedir novo empréstimo se o usuário tiver atraso

* \[x\] **FEATURE:** Ajustar regra de multa

* \[x\] **FEATURE:** Implementar autenticação (Bearer / API Token)