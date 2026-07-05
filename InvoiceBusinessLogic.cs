using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace DataverseInvoicePlugin;

public class InvoiceBusinessLogic
{
    public void ProcessInvoice(Entity invoice, IOrganizationService service)
    {
        var amount = invoice.GetAttributeValue<decimal?>("new_amount");

        if (amount == null)
            throw new InvalidPluginExecutionException("Invoice amount is required.");

        if (amount <= 0)
            throw new InvalidPluginExecutionException("Invoice amount must be greater than 0.");

        var vatAmount = amount.Value * 0.20m;
        var totalAmount = amount.Value + vatAmount;

        invoice["new_vatamount"] = vatAmount;
        invoice["new_totalamount"] = totalAmount;

        var customer = invoice.GetAttributeValue<EntityReference>("new_customerid");

        if (customer == null)
        {
            invoice["new_requiresreview"] = false;
            return;
        }

        var query = new QueryExpression("new_invoice")
        {
            ColumnSet = new ColumnSet(false),
            TopCount = 5
        };

        query.Criteria.AddCondition(
            "new_customerid",
            ConditionOperator.Equal,
            customer.Id
        );

        var existingInvoices = service.RetrieveMultiple(query);

        invoice["new_requiresreview"] = existingInvoices.Entities.Count >= 5;
    }




    
}