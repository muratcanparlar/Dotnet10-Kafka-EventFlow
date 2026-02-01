# Event-Driven Reservation System with .NET 10 & Kafka

This project is a microservices-based reservation system. It demonstrates how to manage asynchronous communication between services using **Event-Driven Architecture (EDA)**. The main goal is to handle the flow from creating a reservation to sending notifications through Kafka.

## 🚀 Architecture Overview

The system consists of three main parts:

1. **Reservation.Api (Producer):** Receives reservation requests from the user, validates them, and sends an event to the `reservation-confirmed-topic` in Kafka.
2. **Apache Kafka (Message Broker):** Manages message storage and ensures data is kept safely and in the right order.
3. **NotificationService (Consumer):** Listens to the Kafka topic, processes the incoming messages, and handles the business logic for notifications.

### 🎨 Architecture Diagram

![Architecture Diagram](./architecture-diagram.png)

## 🛠 Tech Stack

- **Framework:** .NET 10 (Using the latest performance features)
- **Message Broker:** Apache Kafka
- **Containerization:** Docker (For Kafka and Zookeeper setup)
- **Service Type:** ASP.NET Core Web API & Background Worker Service

## 💎 Design Principles & Reliability

In this project, I focused on making the system "production-ready" by implementing these patterns:

- **Idempotency:** I used `ReservationId` to make sure that even if the same message is sent twice, it is only processed once.
- **Order Guarantee:** By using Kafka Partition Keys, I ensured that messages are processed in the correct order.
- **Resilience & Error Handling:** \* **Dead Letter Queue (DLQ):** If a message fails during processing, it is sent to a special `reservation-confirmed-topic-error` topic. This prevents the main flow from getting stuck.
  - **Manual Commit:** I used manual offset commits. This means the message is only marked as "done" in Kafka after the consumer successfully processes it.

## ⚙️ How to Run

1. **Start Kafka and Zookeeper:**

   ```bash
   docker-compose up -d
   ```

2. **Run the Producer (API):**

   ```bash
   dotnet run --project ./ReservationService/ReservationService.Api
   ```

3. **Run the Consumer (Worker):**

   ```bash
   dotnet run --project ./NotificationService/NotificationService.Consumer
   ```

## 🧪 Testing the System

You can test the reservation flow by sending a `POST` request to the API.

**Endpoint:** `POST https://localhost:7184/api/reservation` (Update the port if necessary)

**Example Payload:**

```json
{
  "guestId": "8a0fbb67-e884-4cb9-9869-eeee9703b92f",
  "resarvationStartDate": "2026-06-03T14:00:00Z",
  "resarvationEndDate": "2026-06-13T11:00:00Z",
  "policy": 1,
  "OneDayPrice": 900,
  "roomType": "Suite"
}
```
