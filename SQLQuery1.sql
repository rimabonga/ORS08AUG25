update bor.ListOfValues
set LOVDetail4 = LOVCode
where LOVType = 'Courses' and LOVCode NOT Like 'Bachelor%' 
and LOVCode NOT Like 'Master%' and LOVCode NOT Like 'New Course' and LOVDetail1 = 'University';

update bor.ListOfValues
set LOVCode = CONCAT('Bachelor of ', LOVDetail4), LOVDescription =  CONCAT('Bachelor of ', LOVDetail4)
where LOVDetail4 is not null;

select * from bor.ListOfValues
where LOVDetail4 is not null;

select b.LOVDetail4 from bor.ListOfValues AS B
where LOVDetail4 is not null
GROUP BY B.LOVDetail4;


select V.*, L.LOVDetail4, L.LOVCode from bor.VacMajors as V, 
(select b.LOVDetail4, b.LOVCode from bor.ListOfValues AS B
where LOVDetail4 is not null
GROUP BY B.LOVDetail4, B.LOVCode) AS L
where V.Course = L.LOVDetail4;

Update bor.VacMajors
set bor.VacMajors.Course = bor.tmpView.LOVCode
from bor.VacMajors JOIN 
bor.tmpView
ON bor.VacMajors.Course = bor.tmpView.LOVDetail4;

Update bor.InstnMajors
set bor.InstnMajors.Course = bor.tmpView.LOVCode
from bor.InstnMajors JOIN 
bor.tmpView
ON bor.InstnMajors.Course = bor.tmpView.LOVDetail4;

Update bor.AppnMajors
set bor.AppnMajors.Course = bor.tmpView.LOVCode
from bor.AppnMajors JOIN 
bor.tmpView
ON bor.AppnMajors.Course = bor.tmpView.LOVDetail4;

select * from bor.VacMajors;

select * from bor.InstnMajors;

select * from bor.vAppnShortlistings;

select * from bor.ListOfValues
where LOVType = 'Courses' and LOVCode NOT Like 'Bachelor%' 
and LOVCode NOT Like 'Master%' and LOVCode NOT Like 'New Course' and LOVDetail1 = 'University';


update bor.Appns set AssertAccuracy = 1;
