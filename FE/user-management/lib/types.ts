export type ShipmentType = "Road" | "Air";

export type ShipmentUpsertRequest = {
  shipmentType: ShipmentType;
  trackingCode: string;
  senderName: string;
  weightKg: number;
  lengthCm: number;
  widthCm: number;
  heightCm: number;
  distanceKm: number;
  tollFee?: number;
  isExpress?: boolean;
  securitySurcharge?: number;
  isDangerousGoods?: boolean;
};

export type ShipmentResponse = ShipmentUpsertRequest & {
  id: number;
  calculatedFee: number;
  createdAtUtc: string;
  badgeColor: string;
  iconKey: string;
  summary: string;
};
