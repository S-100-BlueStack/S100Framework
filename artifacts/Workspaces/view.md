## FeatureType (spatial)
```
SELECT
    A.OBJECTID,
	A.GlobalID,
    B.code,
    B.ps,
    A.attributeBindings,
    A.featureBindings,
	A.informationBindings,
	A.compilationScale,
	A.Shape
FROM surface AS A
LEFT JOIN code AS B
    ON A.GlobalID = B.refID
WHERE B.ps = 'S-101
```

## FeatureType
```
SELECT
    A.OBJECTID,
	A.GlobalID,
    B.code,
    B.ps,
    A.attributeBindings,
    A.featureBindings,
	A.informationBindings
FROM featuretype AS A
LEFT JOIN code AS B
    ON A.GlobalID = B.refID
WHERE B.ps = 'S-101
```

## InformationType
```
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
WHERE B.ps = 'S-101
```
