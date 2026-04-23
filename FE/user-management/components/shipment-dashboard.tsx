"use client";

import {
  CloudOutlined,
  DeleteOutlined,
  EditOutlined,
  PlusOutlined,
  ReloadOutlined,
  SearchOutlined,
  SendOutlined,
  TruckOutlined,
} from "@ant-design/icons";
import {
  Button,
  Card,
  Col,
  Drawer,
  Form,
  Input,
  InputNumber,
  Popconfirm,
  Row,
  Select,
  Space,
  Statistic,
  Table,
  Tag,
  Typography,
  message,
} from "antd";
import type { ColumnsType } from "antd/es/table";
import { startTransition, useDeferredValue, useEffect, useMemo, useState } from "react";
import { createShipment, deleteShipment, getShipments, updateShipment } from "@/lib/api";
import type { ShipmentResponse, ShipmentType, ShipmentUpsertRequest } from "@/lib/types";

const shipmentTypeOptions = [
  { label: "Road", value: "Road" },
  { label: "Air", value: "Air" },
] satisfies Array<{ label: ShipmentType; value: ShipmentType }>;

const iconByKey = {
  road: <TruckOutlined />,
  air: <CloudOutlined />,
};

type ShipmentFormValues = ShipmentUpsertRequest;

const currencyFormatter = new Intl.NumberFormat("vi-VN", {
  style: "currency",
  currency: "VND",
  maximumFractionDigits: 0,
});

const numberFormatter = new Intl.NumberFormat("vi-VN", {
  maximumFractionDigits: 2,
});

export function ShipmentDashboard() {
  const [messageApi, contextHolder] = message.useMessage();
  const [form] = Form.useForm<ShipmentFormValues>();
  const [shipments, setShipments] = useState<ShipmentResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [search, setSearch] = useState("");
  const deferredSearch = useDeferredValue(search.trim().toLowerCase());
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [editingShipment, setEditingShipment] = useState<ShipmentResponse | null>(null);
  const shipmentType = Form.useWatch("shipmentType", form) ?? "Road";

  useEffect(() => {
    void refreshShipments();
  }, []);

  async function refreshShipments() {
    setLoading(true);

    try {
      const data = await getShipments();
      startTransition(() => setShipments(data));
    } catch (error) {
      messageApi.error(getErrorMessage(error));
    } finally {
      setLoading(false);
    }
  }

  const filteredShipments = useMemo(() => {
    if (!deferredSearch) {
      return shipments;
    }

    return shipments.filter((shipment) =>
      [shipment.trackingCode, shipment.senderName, shipment.shipmentType, shipment.summary]
        .join(" ")
        .toLowerCase()
        .includes(deferredSearch),
    );
  }, [deferredSearch, shipments]);

  const metrics = useMemo(() => {
    const totalFee = filteredShipments.reduce((sum, shipment) => sum + shipment.calculatedFee, 0);
    const roadCount = filteredShipments.filter((shipment) => shipment.shipmentType === "Road").length;
    const airCount = filteredShipments.filter((shipment) => shipment.shipmentType === "Air").length;

    return {
      totalFee,
      roadCount,
      airCount,
    };
  }, [filteredShipments]);

  const columns: ColumnsType<ShipmentResponse> = [
    {
      title: "KÃªnh váº­n chuyá»ƒn",
      dataIndex: "shipmentType",
      key: "shipmentType",
      render: (_, shipment) => (
        <Space direction="vertical" size={2}>
          <Tag color={shipment.badgeColor} icon={iconByKey[shipment.iconKey as keyof typeof iconByKey]}>
            {shipment.shipmentType}
          </Tag>
          <Typography.Text type="secondary">{shipment.summary}</Typography.Text>
        </Space>
      ),
    },
    {
      title: "MÃ£ váº­n Ä‘Æ¡n",
      dataIndex: "trackingCode",
      key: "trackingCode",
      render: (value: string) => <Typography.Text strong>{value}</Typography.Text>,
    },
    {
      title: "NgÆ°á»i gá»­i",
      dataIndex: "senderName",
      key: "senderName",
    },
    {
      title: "ThÃ´ng sá»‘",
      key: "metrics",
      render: (_, shipment) => (
        <Space direction="vertical" size={1}>
          <Typography.Text>{numberFormatter.format(shipment.weightKg)} kg</Typography.Text>
          <Typography.Text type="secondary">
            {numberFormatter.format(shipment.lengthCm)} x {numberFormatter.format(shipment.widthCm)} x{" "}
            {numberFormatter.format(shipment.heightCm)} cm
          </Typography.Text>
          <Typography.Text type="secondary">{numberFormatter.format(shipment.distanceKm)} km</Typography.Text>
        </Space>
      ),
    },
    {
      title: "Chi phÃ­",
      dataIndex: "calculatedFee",
      key: "calculatedFee",
      align: "right",
      render: (value: number) => <Typography.Text strong>{currencyFormatter.format(value)}</Typography.Text>,
    },
    {
      title: "Thao tÃ¡c",
      key: "actions",
      align: "right",
      render: (_, shipment) => (
        <Space>
          <Button icon={<EditOutlined />} onClick={() => openEditDrawer(shipment)}>
            Sá»­a
          </Button>
          <Popconfirm
            title="XÃ³a váº­n Ä‘Æ¡n?"
            description={`Thao tÃ¡c nÃ y sáº½ xÃ³a ${shipment.trackingCode}.`}
            okText="XÃ³a"
            cancelText="Há»§y"
            onConfirm={() => handleDelete(shipment.id)}
          >
            <Button danger icon={<DeleteOutlined />} />
          </Popconfirm>
        </Space>
      ),
    },
  ];

  function openCreateDrawer() {
    setEditingShipment(null);
    form.resetFields();
    form.setFieldsValue(defaultRoadValues);
    setDrawerOpen(true);
  }

  function openEditDrawer(shipment: ShipmentResponse) {
    setEditingShipment(shipment);
    form.setFieldsValue({
      shipmentType: shipment.shipmentType,
      trackingCode: shipment.trackingCode,
      senderName: shipment.senderName,
      weightKg: shipment.weightKg,
      lengthCm: shipment.lengthCm,
      widthCm: shipment.widthCm,
      heightCm: shipment.heightCm,
      distanceKm: shipment.distanceKm,
      tollFee: shipment.tollFee ?? 0,
      isExpress: shipment.isExpress ?? false,
      securitySurcharge: shipment.securitySurcharge ?? 0,
      isDangerousGoods: shipment.isDangerousGoods ?? false,
    });
    setDrawerOpen(true);
  }

  async function handleDelete(id: number) {
    try {
      await deleteShipment(id);
      messageApi.success("ÄÃ£ xÃ³a váº­n Ä‘Æ¡n.");
      await refreshShipments();
    } catch (error) {
      messageApi.error(getErrorMessage(error));
    }
  }

  async function handleSubmit(values: ShipmentFormValues) {
    setSubmitting(true);

    try {
      const payload = sanitizePayload(values);

      if (editingShipment) {
        await updateShipment(editingShipment.id, payload);
        messageApi.success("ÄÃ£ cáº­p nháº­t váº­n Ä‘Æ¡n.");
      } else {
        await createShipment(payload);
        messageApi.success("ÄÃ£ táº¡o váº­n Ä‘Æ¡n.");
      }

      setDrawerOpen(false);
      form.resetFields();
      await refreshShipments();
    } catch (error) {
      messageApi.error(getErrorMessage(error));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="page-shell">
      {contextHolder}
      <div className="dashboard-grid">
        <Space direction="vertical" size={24} style={{ width: "100%" }}>
          <Card
            className="glass-panel"
            styles={{ body: { padding: 28 } }}
            style={{ borderRadius: 32, overflow: "hidden" }}
          >
            <Row gutter={[24, 24]} align="middle">
              <Col xs={24} lg={14}>
                <Space direction="vertical" size={12}>
                  <span className="section-label">Chiwawa Logistics Control Room</span>
                  <Typography.Title
                    level={1}
                    className="hero-title"
                    style={{ margin: 0, fontSize: "clamp(2.2rem, 5vw, 4.5rem)" }}
                  >
                    TÃ­nh phÃ­ váº­n táº£i Ä‘a phÆ°Æ¡ng thá»©c báº±ng Strategy Pattern.
                  </Typography.Title>
                  <Typography.Paragraph className="subtle-text" style={{ fontSize: 16, marginBottom: 0 }}>
                    Backend tÃ¡ch chiáº¿n lÆ°á»£c tÃ­nh phÃ­ theo loáº¡i váº­n Ä‘Æ¡n, frontend chá»‰ hiá»ƒn thá»‹ vÃ  thao tÃ¡c CRUD
                    dá»±a trÃªn contract thá»‘ng nháº¥t tá»« API.
                  </Typography.Paragraph>
                </Space>
              </Col>
              <Col xs={24} lg={10}>
                <Space direction="vertical" size={12} style={{ width: "100%" }}>
                  <Card
                    style={{
                      borderRadius: 24,
                      background: "linear-gradient(135deg, rgba(124,45,18,0.95), rgba(180,83,9,0.78))",
                      color: "white",
                    }}
                  >
                    <Space direction="vertical" size={4}>
                      <Typography.Text style={{ color: "rgba(255,255,255,0.78)" }}>
                        Tá»•ng chi phÃ­ Ä‘ang quáº£n lÃ½
                      </Typography.Text>
                      <div className="metric-value">{currencyFormatter.format(metrics.totalFee)}</div>
                    </Space>
                  </Card>
                  <Row gutter={12}>
                    <Col span={12}>
                      <Card style={{ borderRadius: 24 }}>
                        <Statistic title="Road" value={metrics.roadCount} prefix={<TruckOutlined />} />
                      </Card>
                    </Col>
                    <Col span={12}>
                      <Card style={{ borderRadius: 24 }}>
                        <Statistic title="Air" value={metrics.airCount} prefix={<CloudOutlined />} />
                      </Card>
                    </Col>
                  </Row>
                </Space>
              </Col>
            </Row>
          </Card>

          <Card className="glass-panel table-shell" styles={{ body: { padding: 20 } }} style={{ borderRadius: 32 }}>
            <Space direction="vertical" size={18} style={{ width: "100%" }}>
              <Row gutter={[12, 12]} justify="space-between" align="middle">
                <Col xs={24} md={12}>
                  <Space direction="vertical" size={2}>
                    <Typography.Title level={3} style={{ margin: 0 }}>
                      Danh sÃ¡ch váº­n Ä‘Æ¡n
                    </Typography.Title>
                    <Typography.Text type="secondary">
                      Server Ä‘Ã£ phÃ¢n loáº¡i mÃ u vÃ  icon theo tá»«ng loáº¡i hÃ¬nh váº­n chuyá»ƒn.
                    </Typography.Text>
                  </Space>
                </Col>
                <Col xs={24} md={12}>
                  <Space wrap style={{ justifyContent: "flex-end", width: "100%" }}>
                    <Input
                      allowClear
                      prefix={<SearchOutlined />}
                      placeholder="TÃ¬m theo mÃ£, ngÆ°á»i gá»­i hoáº·c mÃ´ táº£"
                      style={{ width: 300, maxWidth: "100%" }}
                      value={search}
                      onChange={(event) => setSearch(event.target.value)}
                    />
                    <Button icon={<ReloadOutlined />} onClick={() => void refreshShipments()}>
                      LÃ m má»›i
                    </Button>
                    <Button type="primary" icon={<PlusOutlined />} onClick={openCreateDrawer}>
                      ThÃªm váº­n Ä‘Æ¡n
                    </Button>
                  </Space>
                </Col>
              </Row>

              <Table
                columns={columns}
                dataSource={filteredShipments}
                loading={loading}
                rowKey="id"
                pagination={{ pageSize: 6, showSizeChanger: false }}
                scroll={{ x: 980 }}
              />
            </Space>
          </Card>
        </Space>

        <Drawer
          destroyOnHidden
          title={editingShipment ? "Cáº­p nháº­t váº­n Ä‘Æ¡n" : "Táº¡o váº­n Ä‘Æ¡n má»›i"}
          open={drawerOpen}
          width={520}
          onClose={() => setDrawerOpen(false)}
          extra={
            <Button type="primary" loading={submitting} icon={<SendOutlined />} onClick={() => form.submit()}>
              {editingShipment ? "LÆ°u thay Ä‘á»•i" : "Táº¡o váº­n Ä‘Æ¡n"}
            </Button>
          }
        >
          <Form<ShipmentFormValues>
            form={form}
            layout="vertical"
            initialValues={defaultRoadValues}
            onFinish={(values) => void handleSubmit(values)}
          >
            <Form.Item<ShipmentFormValues> name="shipmentType" label="Loáº¡i váº­n Ä‘Æ¡n" rules={[{ required: true }]}>
              <Select
                options={shipmentTypeOptions}
                onChange={(value: ShipmentType) =>
                  form.setFieldsValue(
                    value === "Road"
                      ? { tollFee: 0, isExpress: false, securitySurcharge: undefined, isDangerousGoods: undefined }
                      : { securitySurcharge: 0, isDangerousGoods: false, tollFee: undefined, isExpress: undefined },
                  )
                }
              />
            </Form.Item>

            <Row gutter={12}>
              <Col span={12}>
                <Form.Item name="trackingCode" label="MÃ£ váº­n Ä‘Æ¡n" rules={[{ required: true, whitespace: true }]}>
                  <Input placeholder="ROAD-001" />
                </Form.Item>
              </Col>
              <Col span={12}>
                <Form.Item name="senderName" label="NgÆ°á»i gá»­i" rules={[{ required: true, whitespace: true }]}>
                  <Input placeholder="Nguyen Van A" />
                </Form.Item>
              </Col>
            </Row>

            <Row gutter={12}>
              <Col span={12}>
                <Form.Item name="weightKg" label="Trá»ng lÆ°á»£ng (kg)" rules={[{ required: true }]}>
                  <InputNumber min={0.1} style={{ width: "100%" }} />
                </Form.Item>
              </Col>
              <Col span={12}>
                <Form.Item name="distanceKm" label="Khoáº£ng cÃ¡ch (km)" rules={[{ required: true }]}>
                  <InputNumber min={1} style={{ width: "100%" }} />
                </Form.Item>
              </Col>
            </Row>

            <Row gutter={12}>
              <Col span={8}>
                <Form.Item name="lengthCm" label="DÃ i (cm)" rules={[{ required: true }]}>
                  <InputNumber min={1} style={{ width: "100%" }} />
                </Form.Item>
              </Col>
              <Col span={8}>
                <Form.Item name="widthCm" label="Rá»™ng (cm)" rules={[{ required: true }]}>
                  <InputNumber min={1} style={{ width: "100%" }} />
                </Form.Item>
              </Col>
              <Col span={8}>
                <Form.Item name="heightCm" label="Cao (cm)" rules={[{ required: true }]}>
                  <InputNumber min={1} style={{ width: "100%" }} />
                </Form.Item>
              </Col>
            </Row>

            {shipmentType === "Road" ? (
              <Row gutter={12}>
                <Col span={12}>
                  <Form.Item name="tollFee" label="PhÃ­ cáº§u Ä‘Æ°á»ng (VND)" rules={[{ required: true }]}>
                    <InputNumber min={0} style={{ width: "100%" }} />
                  </Form.Item>
                </Col>
                <Col span={12}>
                  <Form.Item name="isExpress" label="Giao há»a tá»‘c" rules={[{ required: true }]}>
                    <Select
                      options={[
                        { label: "KhÃ´ng", value: false },
                        { label: "CÃ³", value: true },
                      ]}
                    />
                  </Form.Item>
                </Col>
              </Row>
            ) : (
              <Row gutter={12}>
                <Col span={12}>
                  <Form.Item name="securitySurcharge" label="Phá»¥ phÃ­ an ninh (VND)" rules={[{ required: true }]}>
                    <InputNumber min={0} style={{ width: "100%" }} />
                  </Form.Item>
                </Col>
                <Col span={12}>
                  <Form.Item name="isDangerousGoods" label="HÃ ng nguy hiá»ƒm" rules={[{ required: true }]}>
                    <Select
                      options={[
                        { label: "KhÃ´ng", value: false },
                        { label: "CÃ³", value: true },
                      ]}
                    />
                  </Form.Item>
                </Col>
              </Row>
            )}
          </Form>
        </Drawer>
      </div>
    </div>
  );
}

const defaultRoadValues: ShipmentFormValues = {
  shipmentType: "Road",
  trackingCode: "",
  senderName: "",
  weightKg: 1,
  lengthCm: 10,
  widthCm: 10,
  heightCm: 10,
  distanceKm: 1,
  tollFee: 0,
  isExpress: false,
};

function sanitizePayload(values: ShipmentFormValues): ShipmentUpsertRequest {
  return values.shipmentType === "Road"
    ? {
        shipmentType: values.shipmentType,
        trackingCode: values.trackingCode,
        senderName: values.senderName,
        weightKg: values.weightKg,
        lengthCm: values.lengthCm,
        widthCm: values.widthCm,
        heightCm: values.heightCm,
        distanceKm: values.distanceKm,
        tollFee: values.tollFee ?? 0,
        isExpress: values.isExpress ?? false,
      }
    : {
        shipmentType: values.shipmentType,
        trackingCode: values.trackingCode,
        senderName: values.senderName,
        weightKg: values.weightKg,
        lengthCm: values.lengthCm,
        widthCm: values.widthCm,
        heightCm: values.heightCm,
        distanceKm: values.distanceKm,
        securitySurcharge: values.securitySurcharge ?? 0,
        isDangerousGoods: values.isDangerousGoods ?? false,
      };
}

function getErrorMessage(error: unknown) {
  if (error instanceof Error) {
    return error.message;
  }

  return "KhÃ´ng thá»ƒ hoÃ n thÃ nh thao tÃ¡c vá»›i API.";
}
