import { HubConnectionBuilder, LogLevel } from "@microsoft/signalr";

// Keep this connection in a React ref/service so it is not recreated on render.
export function createOrderHub({ getAccessToken, getOrder, onStatusChanged, onConnectionState }) {
  const watchedOrderIds = new Set();

  const connection = new HubConnectionBuilder()
    .withUrl("https://localhost:7135/hubs/orders", {
      accessTokenFactory: getAccessToken,
    })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Information)
    .build();

  connection.on("OrderStatusChanged", (statusDto) => onStatusChanged(statusDto));
  connection.onreconnecting((error) => onConnectionState?.("reconnecting", error));
  connection.onreconnected(async () => {
    onConnectionState?.("connected");
    // SignalR groups are connection-scoped. A new connection must rejoin them.
    for (const orderId of watchedOrderIds) {
      await connection.invoke("Watch", orderId);
      // Realtime messages are not a durable event log; HTTP restores current truth.
      const currentOrder = await getOrder(orderId);
      onStatusChanged({ orderId, status: currentOrder.status, changedAtUtc: null, refetched: true });
    }
  });
  connection.onclose((error) => onConnectionState?.("disconnected", error));

  return {
    connection,
    async start() { if (connection.state === "Disconnected") await connection.start(); },
    async watch(orderId) {
      watchedOrderIds.add(orderId);
      if (connection.state !== "Connected") await connection.start();
      await connection.invoke("Watch", orderId);
    },
    async stopWatching(orderId) {
      watchedOrderIds.delete(orderId);
      if (connection.state === "Connected") await connection.invoke("StopWatching", orderId);
    },
    async stop() { watchedOrderIds.clear(); await connection.stop(); },
  };
}
