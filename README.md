# 📱 WEX - Desafio POO: Sistema de Celulares

Este projeto é a solução do desafio **POO Celular** proposto na trilha da WEX na DIO.  
O objetivo é aplicar os conceitos de **Programação Orientada a Objetos (POO)** em C#, criando um sistema simples para representar diferentes tipos de smartphones.

---

## 🚀 Objetivos do Desafio

- Criar uma classe **abstrata** `Smartphone` com atributos e métodos comuns.
- Criar classes concretas (`Nokia` e `Iphone`) que **herdem** de `Smartphone` e implementem comportamentos específicos.
- Demonstrar o uso de **abstração**, **herança** e **polimorfismo**.
- Validar entradas e tratar erros de forma adequada.

---

## 🛠️ Estrutura do Projeto

```
📂 wex-poo-celular
├── 📂 Celulares
│ ├── 📂 Models
│ │ ├── Smartphone.cs
│ │ ├── Nokia.cs
│ │ └── Iphone.cs
│ └── Program.cs
├── .gitignore
└── README.md
```

---

## 💻 Tecnologias Utilizadas

- **.NET 8.0**
- **C#**
- Programação Orientada a Objetos (POO)

---

## ▶️ Como Executar

1. **Clonar o repositório**
   ```bash
   git clone https://github.com/Nai-nailinha/wex-poo-celular.git
   ```
2. Entrar na pasta e rodar
  ```
  cd wex-poo-celular/Celulares
  dotnet run
  ```

📌 Exemplo de Saída
```
Nokia 3310 | IMEI: N-1234567890 | 4GB
Ligando de 81-90000-0001...
Recebendo ligação...
[Nokia Store] Instalando "WhatsApp" no Nokia 3310...

Iphone 14 Pro | IMEI: I-0987654321 | 256GB
Ligando de 81-90000-0002...
Recebendo ligação...
[App Store] Instalando "Instagram" no iPhone 14 Pro...
Novo número do iPhone: 81-98888-7777
```

🏆 Conceitos Praticados
Abstração: A classe Smartphone define o que todo celular deve ter.

Herança: Nokia e Iphone herdam atributos e métodos de Smartphone.

Polimorfismo: As classes filhas personalizam o método InstalarAplicativo.

Encapsulamento: Atributos como Numero são protegidos contra modificações indevidas.

Validação: Uso de ArgumentException para evitar dados inválidos.

✍️ Autoria: Enaile Lopes

Desenvolvido como parte do aprendizado na trilha WEX - DIO

