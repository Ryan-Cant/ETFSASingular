BEGIN TRAN

SELECT * FROM SystemSettingValues WHERE PropertyName IN ('ModelPortfolioMinimumTradeValue', 'InstrumentMinimumTradeValue')

DELETE FROM SystemSettingValues
WHERE PropertyName IN (
	'ModelPortfolioMinimumTradeValue',
	'InstrumentMinimumTradeValue'
)

SELECT * FROM SystemSettingValues WHERE PropertyName IN ('ModelPortfolioMinimumTradeValue', 'InstrumentMinimumTradeValue')

ROLLBACK TRAN