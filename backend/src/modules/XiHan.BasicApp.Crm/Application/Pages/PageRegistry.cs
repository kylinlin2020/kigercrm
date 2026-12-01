using XiHan.BasicApp.Crm.Domain.Permissions;
using XiHan.BasicApp.Saas.Application.Pages;
using XiHan.BasicApp.Saas.Domain.Entities;

namespace XiHan.BasicApp.Crm.Application.Pages;

/// <summary>Single source of truth for CRM navigation pages and button permissions.</summary>
public static class PageRegistry
{
    public const string CrmDirectoryCode = "crm";

    public static IReadOnlyList<PageDescriptor> All { get; } =
    [
        new(CrmDirectoryCode, "CRM", "menu.crm", MenuType.Directory, "/crm", "Crm", null, null, null, "lucide:users", 500),
        new("crm_customers", "客户", "menu.crm_customers", MenuType.Menu, "/crm/customers", "CrmCustomer", "Crm/Customer/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:building-2", 510),
        new("crm_customer_pool", "客户公海", "menu.crm_customer_pool", MenuType.Menu, "/crm/customer-pool", "CrmCustomerPool", "Crm/CustomerPool/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:users-round", 512),
        new("crm_background_research", "背景调研", "menu.crm_background_research", MenuType.Menu, "/crm/background-research", "CrmBackgroundResearch", "Crm/BackgroundResearch/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:file-search", 513),
        new("crm_outreach_draft", "邮件草稿审批", "menu.crm_outreach_draft", MenuType.Menu, "/crm/outreach-draft", "CrmOutreachDraft", "Crm/OutreachDraft/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:mail-check", 514),
        new("crm_contacts", "联系人", "menu.crm_contacts", MenuType.Menu, "/crm/contacts", "CrmContact", "Crm/Contact/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:contact", 515),
        new("crm_activities", "活动记录", "menu.crm_activities", MenuType.Menu, "/crm/activities", "CrmActivity", "Crm/Activity/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:history", 525),
        new("crm_leads", "销售线索", "menu.crm_leads", MenuType.Menu, "/crm/leads", "CrmLead", "Crm/Lead/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:user-round-search", 520),
        new("crm_opportunities", "商机", "menu.crm_opportunities", MenuType.Menu, "/crm/opportunities", "CrmOpportunity", "Crm/Opportunity/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:chart-no-axes-combined", 530),
        new("crm_tasks", "任务", "menu.crm_tasks", MenuType.Menu, "/crm/tasks", "CrmTask", "Crm/Task/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:list-checks", 540),
        new("crm_quotes", "报价", "menu.crm_quotes", MenuType.Menu, "/crm/quotes", "CrmQuote", "Crm/Quote/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:file-text", 550),
        new("crm_sales_orders", "销售订单", "menu.crm_sales_orders", MenuType.Menu, "/crm/sales-orders", "CrmSalesOrder", "Crm/SalesOrder/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:shopping-cart", 560),
        new("crm_shipments", "发货管理", "menu.crm_shipments", MenuType.Menu, "/crm/shipments", "CrmShipment", "Crm/Shipment/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:truck", 570),
        new("crm_prospecting", "自动获客", "menu.crm_prospecting", MenuType.Menu, "/crm/prospecting", "CrmProspecting", "Crm/Prospecting/Index", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:radar", 580),
        new("crm_prospecting_planning", "规划与调度", "menu.crm_prospecting_planning", MenuType.Menu, "/crm/prospecting-planning", "CrmProspectingPlanning", "Crm/Prospecting/Planning", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:calendar-clock", 581),
        new("crm_prospecting_dashboard", "效果看板", "menu.crm_prospecting_dashboard", MenuType.Menu, "/crm/prospecting-dashboard", "CrmProspectingDashboard", "Crm/Prospecting/Dashboard", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:chart-no-axes-combined", 582),
        new("crm_prospecting_training", "外联与培训", "menu.crm_prospecting_training", MenuType.Menu, "/crm/prospecting-training", "CrmProspectingTraining", "Crm/Prospecting/Training", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:graduation-cap", 583),
        new("crm_prospecting_data", "数据工具", "menu.crm_prospecting_data", MenuType.Menu, "/crm/prospecting-data", "CrmProspectingData", "Crm/Prospecting/Data", CrmDirectoryCode, CrmPermissionCodes.Read, "lucide:database", 584),
    ];

    public static IReadOnlyList<ButtonDescriptor> Buttons { get; } =
    [
        new("crm_customers.create", "新建", "crm_customers", CrmPermissionCodes.Create, 1),
        new("crm_customers.update", "编辑", "crm_customers", CrmPermissionCodes.Update, 2),
        new("crm_customers.delete", "删除", "crm_customers", CrmPermissionCodes.Delete, 3),
        new("crm_customers.export", "导出", "crm_customers", CrmPermissionCodes.Execute, 4),
        new("crm_contacts.create", "新建", "crm_contacts", CrmPermissionCodes.Create, 1),
        new("crm_contacts.update", "编辑", "crm_contacts", CrmPermissionCodes.Update, 2),
        new("crm_contacts.delete", "删除", "crm_contacts", CrmPermissionCodes.Delete, 3),
        new("crm_contacts.export", "导出", "crm_contacts", CrmPermissionCodes.Execute, 4),
        new("crm_activities.create", "新建", "crm_activities", CrmPermissionCodes.Create, 1),
        new("crm_activities.update", "编辑", "crm_activities", CrmPermissionCodes.Update, 2),
        new("crm_activities.delete", "删除", "crm_activities", CrmPermissionCodes.Delete, 3),
        new("crm_leads.create", "新建", "crm_leads", CrmPermissionCodes.Create, 1),
        new("crm_leads.update", "编辑", "crm_leads", CrmPermissionCodes.Update, 2),
        new("crm_leads.delete", "删除", "crm_leads", CrmPermissionCodes.Delete, 3),
        new("crm_leads.convert", "转化", "crm_leads", CrmPermissionCodes.Execute, 4),
        new("crm_leads.export", "导出", "crm_leads", CrmPermissionCodes.Execute, 5),
        new("crm_opportunities.create", "新建", "crm_opportunities", CrmPermissionCodes.Create, 1),
        new("crm_opportunities.update", "编辑", "crm_opportunities", CrmPermissionCodes.Update, 2),
        new("crm_opportunities.delete", "删除", "crm_opportunities", CrmPermissionCodes.Delete, 3),
        new("crm_opportunities.export", "导出", "crm_opportunities", CrmPermissionCodes.Execute, 4),
        new("crm_tasks.create", "新建", "crm_tasks", CrmPermissionCodes.Create, 1),
        new("crm_tasks.update", "编辑", "crm_tasks", CrmPermissionCodes.Update, 2),
        new("crm_tasks.delete", "删除", "crm_tasks", CrmPermissionCodes.Delete, 3),
        new("crm_quotes.create", "新建", "crm_quotes", CrmPermissionCodes.Create, 1),
        new("crm_quotes.execute", "执行", "crm_quotes", CrmPermissionCodes.Execute, 2),
        new("crm_quotes.export", "导出", "crm_quotes", CrmPermissionCodes.Execute, 3),
        new("crm_sales_orders.create", "新建", "crm_sales_orders", CrmPermissionCodes.Create, 1),
        new("crm_sales_orders.update", "编辑", "crm_sales_orders", CrmPermissionCodes.Update, 2),
        new("crm_sales_orders.execute", "执行", "crm_sales_orders", CrmPermissionCodes.Execute, 2),
        new("crm_sales_orders.export", "导出", "crm_sales_orders", CrmPermissionCodes.Execute, 3),
        new("crm_shipments.create", "新建", "crm_shipments", CrmPermissionCodes.Create, 1),
        new("crm_shipments.execute", "执行", "crm_shipments", CrmPermissionCodes.Execute, 2),
        new("crm_shipments.export", "导出", "crm_shipments", CrmPermissionCodes.Execute, 3),
        new("crm_prospecting.create", "新建", "crm_prospecting", CrmPermissionCodes.Create, 1),
        new("crm_prospecting.execute", "执行", "crm_prospecting", CrmPermissionCodes.Execute, 2),
        new("crm_prospecting.export", "导出", "crm_prospecting", CrmPermissionCodes.Execute, 3),
        new("crm_prospecting.convert_lead", "转线索", "crm_prospecting", CrmPermissionCodes.Create, 4),
        // 仪表盘 CRM 数据 widget 的门控按钮：有自动获客读权限的用户在仪表盘看到真实业务数据
        new("crm_prospecting.dashboard_widgets", "仪表盘 CRM 数据", "crm_prospecting", CrmPermissionCodes.Read, 5),
        // 客户公海：领取/退回/分配为写操作，独立于页面读权限
        new("crm_customer_pool.execute", "领取与分配", "crm_customer_pool", CrmPermissionCodes.Execute, 1),
        // 背景调研：生成/审核/导出
        new("crm_background_research.execute", "生成调研", "crm_background_research", CrmPermissionCodes.Execute, 1),
        new("crm_background_research.update", "审核机会", "crm_background_research", CrmPermissionCodes.Update, 2),
        // 邮件草稿：审核通过/驳回
        new("crm_outreach_draft.update", "草稿审核", "crm_outreach_draft", CrmPermissionCodes.Update, 1),
        // 培训：题目/试卷/证书为管理写操作
        new("crm_prospecting_training.create", "题库维护", "crm_prospecting_training", CrmPermissionCodes.Create, 1),
        new("crm_prospecting_training.execute", "考试与发证", "crm_prospecting_training", CrmPermissionCodes.Execute, 2),
        // 数据工具：导入/OCR/导出/清除凭证
        new("crm_prospecting_data.create", "数据导入", "crm_prospecting_data", CrmPermissionCodes.Create, 1),
        new("crm_prospecting_data.execute", "数据处理", "crm_prospecting_data", CrmPermissionCodes.Execute, 2),
    ];
}
