using DataverseInvoicePlugin;
using Microsoft.Xrm.Sdk;

var invoice = new Entity("new_invoice");
invoice["new_amount"] = 100m;

var logic = new InvoiceBusinessLogic();
logic.ProcessInvoice(invoice, null);

Console.WriteLine($"VAT: {invoice["new_vatamount"]}");
Console.WriteLine($"Total: {invoice["new_totalamount"]}");
Console.WriteLine($"Requires review: {invoice["new_requiresreview"]}");