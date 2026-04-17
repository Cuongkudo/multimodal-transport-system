import type { ShipmentResponse, ShipmentUpsertRequest } from "@/lib/types";

const apiBaseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5279/api";

export async function getShipments() {
  return request<ShipmentResponse[]>("/shipments");
}

export async function createShipment(payload: ShipmentUpsertRequest) {
  return request<ShipmentResponse>("/shipments", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateShipment(id: number, payload: ShipmentUpsertRequest) {
  return request<ShipmentResponse>(`/shipments/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function deleteShipment(id: number) {
  return request<void>(`/shipments/${id}`, {
    method: "DELETE",
  });
}

async function request<T>(path: string, init?: RequestInit) {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {}),
    },
    cache: "no-store",
  });

  if (!response.ok) {
    const payload = (await tryParseJson(response)) as { detail?: string } | null;
    throw new Error(payload?.detail ?? "API trả về lỗi không xác định.");
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

async function tryParseJson(response: Response) {
  try {
    return await response.json();
  } catch {
    return null;
  }
}
