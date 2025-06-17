USE [EtfSA_Neo_UAT]
GO

BEGIN TRAN

SELECT 'Banking documents being inserted into InvestorBankDetailDocuments (preview)'
SELECT
    ibd.InvestorBankDetailID,
    id.RecordUID,
    id.DocumentID,
    id.InvestorID,
    id.DocumentTypeID,
    1 AS CreatedBy,
    id.CreatedDate,
    id.ApprovedBy,
    id.ApprovedDateTime,
    id.RejectedBy,
    id.RejectedDateTime,
    id.RejectedReason
FROM InvestorDocuments id
INNER JOIN DocumentTypes dt ON id.DocumentTypeID = dt.DocumentTypeID
INNER JOIN InvestorBankDetails ibd ON ibd.InvestorID = id.InvestorID
WHERE dt.BankingDocumentInd = 1 
    AND ibd.OldInd = 0 
    AND ibd.ThirdPartyIDNo = ''
ORDER BY DocumentID, id.InvestorID

SELECT 'Rows inserted into InvestorBankDetailDocuments'
INSERT INTO InvestorBankDetailDocuments (
    InvestorBankDetailID,
    RecordUID,
    DocumentID,
    InvestorID,
    DocumentTypeID,
    CreatedBy,
    CreatedDate,
    ApprovedBy,
    ApprovedDateTime,
    RejectedBy,
    RejectedDateTime,
    RejectedReason
)
OUTPUT INSERTED.*
SELECT
    ibd.InvestorBankDetailID,
    id.RecordUID,
    id.DocumentID,
    id.InvestorID,
    id.DocumentTypeID,
    1 AS CreatedBy,
    id.CreatedDate,
    id.ApprovedBy,
    id.ApprovedDateTime,
    id.RejectedBy,
    id.RejectedDateTime,
    id.RejectedReason
FROM InvestorDocuments id
INNER JOIN DocumentTypes dt ON id.DocumentTypeID = dt.DocumentTypeID
INNER JOIN InvestorBankDetails ibd ON ibd.InvestorID = id.InvestorID
WHERE dt.BankingDocumentInd = 1 
    AND ibd.OldInd = 0 
    AND ibd.ThirdPartyIDNo = ''

ROLLBACK TRAN