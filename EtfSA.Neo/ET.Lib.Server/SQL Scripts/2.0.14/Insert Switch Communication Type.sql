
BEGIN TRAN

SELECT * 
FROM CommunicationTypes

INSERT INTO CommunicationTypes(CommunicationTypeID, CommunicationType, EmailTemplate, SMSTemplate)
VALUES(30, 
'Switch Order Failed', 
'Dear <FirstName>,
<br />
Thank you for using The etfSA Investor Hub.
<br />
Unfortunately it seems like there was a problem with submitting your switch order for R<Value> from <FromInstrument> to <ToInstruments>. Accordingly we have cancelled this order and it will no longer reflect on your account. 
<br />
Please contact us on 010 446 0378 or info@etfsa.co.za</a> for more information.
<br />
Kind regards,
etfSA Portfolio Management Companty (Pty) Ltd
FSP40107',
''
)

SELECT * 
FROM CommunicationTypes

ROLLBACK