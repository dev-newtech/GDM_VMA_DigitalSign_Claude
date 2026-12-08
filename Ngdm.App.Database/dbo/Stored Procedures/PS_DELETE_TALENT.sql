
CREATE PROCEDURE [dbo].[PS_DELETE_TALENT]
	@talentId numeric,
	@sociCode varchar(3)
AS 
BEGIN 

	 --DELETE FROM dbo.Affaire WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode

	 DELETE dt 
	FROM dbo.Detail_Planning dt 
	INNER JOIN dbo.Planning p on  dt.PLAN_ID=p.PLAN_ID 
	WHERE p.TALE_ID = @talentId 

	DELETE FROM dbo.Planning WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode

	 DELETE FROM dbo.TVA_Talent_Compteur WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 DELETE FROM dbo.Activite_Talent WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 DELETE FROM dbo.Herite WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 DELETE FROM dbo.Parle WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 DELETE FROM dbo.Pratique WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 DELETE FROM dbo.Specialite_Talent WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 DELETE FROM dbo.Distinction WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 --DELETE FROM dbo.Echeance WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 DELETE FROM dbo.Mandat WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
	 DELETE FROM dbo.Reference_CV WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode

	 DELETE FROM dbo.Talent WHERE TALE_ID = @talentId AND SOCI_CODE =@sociCode
END


--###################################################################################