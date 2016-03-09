
CREATE PROCEDURE GetProcs.getROPaymentMethodList
AS

SET NOCOUNT ON

SELECT PaymentMethodID, PaymentMethod, SwitchInd
FROM PaymentMethods



RETURN