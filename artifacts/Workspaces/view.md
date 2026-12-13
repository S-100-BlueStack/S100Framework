SELECT
    A.OBJECTID,
	A.GlobalID,
    B.code,
    B.ps,
    A.attributeBindings,
	A.informationBindings
FROM informationtype AS A
LEFT JOIN code AS B
    ON A.GlobalID = B.refID
WHERE B.ps = 'S-101'