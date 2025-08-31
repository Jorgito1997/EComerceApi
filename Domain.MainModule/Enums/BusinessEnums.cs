namespace Domain.MainModule.Enums
{
    public enum PermissionAction { View, List, Create, Update, Remove, Full }
    public enum OrderStatusType { UnAssigned, InProcess, PendingDelivery, Delivered, Rejected, UnSolvable }
    public enum OrderPriorityType { None, Low, Middle, Hight }
    public enum SecurityModeType { Password, Pattern }
    public enum PaymentModeType { Cash, Transaction, CreditCard }
    public enum InventoryMovementType { Inbound, Outbound, Transfer, Adjustment }
    public enum SaleEnumType { Product, Service, Mix }
    public enum IncomeEnumType { Sale, SoftwareService, HardwareService, Custom, RepairOrder }
}