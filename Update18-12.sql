use store;
alter table customer rename column اسم_العميل to Customer_Name;
alter table customer rename column العنوان to Customer_Address;
alter table customer rename column الهاتف to Customer_Phone;

alter table orderd_products rename column الكمية to Quantity;
alter table orderd_products rename column السعر to Price;

alter table orders rename column التاريخ to Order_Date;
alter table orders rename column الإجمالي to Total;
alter table orders rename column المدفوع to Payed;
alter table orders rename column المتبقي to Rest;

alter table product rename column اسم_المنتج to Product_Name;
alter table product rename column سعر_المنتج to Product_Price;

alter table shipping rename column تكلفة_الشحن to Charge_Cost;
alter table shipping rename column كود_الشحنة to Charge_Code;
alter table shipping rename column االحالة to Charge_Status;
