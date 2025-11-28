# 🏨 HotelReservaLab – Sistema de Reservas de Hotel em C#

Este projeto é um LAB em C# para praticar **orientação a objetos**, **lógica de negócio** e **boas práticas de modelagem**, simulando um sistema simples de reserva de hotel.

---

## 🎯 Objetivo

Construir um sistema de hospedagem com:

- **Pessoa** → representa o hóspede
- **Suíte** → representa o tipo de quarto
- **Reserva** → relaciona hóspedes com suíte e dias reservados

Regras principais:

- A quantidade de hóspedes não pode ultrapassar a **capacidade da suíte**.
- O sistema deve calcular o **valor total da reserva**.
- Se a reserva for maior que **10 dias**, deve ser aplicado um **desconto de 10%** no valor total.

---

## 🧱 Estrutura do Projeto

```text
HotelReservaLab/
  ├── HotelReservaLab.csproj
  ├── Program.cs
  └── Models/
      ├── Pessoa.cs
      ├── Suite.cs
      └── Reserva.cs
