using System;
using Microsoft.Xrm.Sdk;

namespace DataverseInvoicePlugin;

public class InvoiceCreatePlugin : IPlugin
{
    public void Execute(IServiceProvider serviceProvider)
    {
        var context = (IPluginExecutionContext)
            serviceProvider.GetService(typeof(IPluginExecutionContext));

        var serviceFactory = (IOrganizationServiceFactory)
            serviceProvider.GetService(typeof(IOrganizationServiceFactory));

        var service = serviceFactory.CreateOrganizationService(context.UserId);

        if (!context.InputParameters.Contains("Target") ||
            context.InputParameters["Target"] is not Entity invoice)
        {
            return;
        }

        var businessLogic = new InvoiceBusinessLogic();
        businessLogic.ProcessInvoice(invoice, service);
    }
}