using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;

namespace CommonSavings.Controllers
{
[RoutePrefix("dBCreate")]
public class dBCreateController : ApiController
{
private GlobalMethods G_Obj = new GlobalMethods();

#region CreateOrRecreateStoredProcedure
[HttpPost]
[Route("CreateOrRecreateStoredProcedure")]
public IHttpActionResult CreateOrRecreateStoredProcedure()
{
            try
            {
                string dropProcedureCommand = @"
IF OBJECT_ID('dbo.INSERTUSERDETAIL', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.INSERTUSERDETAIL;
END;

IF OBJECT_ID('dbo.INSERTUSERMASTER', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.INSERTUSERMASTER;
END

IF OBJECT_ID('dbo.GET_ONEWEEK_RATE', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_ONEWEEK_RATE;
END;

IF OBJECT_ID('dbo.GET_ONEMONTH_RATE', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_ONEMONTH_RATE;
END

IF OBJECT_ID('dbo.GET_SIXMONTH_RATE', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_SIXMONTH_RATE;
END

IF OBJECT_ID('dbo.GET_ONEYEAR_RATE', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_ONEYEAR_RATE;
END

IF OBJECT_ID('dbo.[GETGOLDRATE]', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.[GETGOLDRATE];
END

IF OBJECT_ID('dbo.INSERTSCHEMETRAN', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.INSERTSCHEMETRAN;
END


IF OBJECT_ID('dbo.[INSERTSCHEMEMAST]', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.[INSERTSCHEMEMAST];
END


                     

IF OBJECT_ID('dbo.INSERTSCHEMEPG', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.INSERTSCHEMEPG;
END

IF OBJECT_ID('dbo.PAYDUE_GETLIVESCHEMES', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.PAYDUE_GETLIVESCHEMES;
END

IF OBJECT_ID('dbo.REMINDER_SMS', 'P') IS NOT NULL
BEGIN             
DROP PROCEDURE dbo.REMINDER_SMS;
END

IF OBJECT_ID('dbo.SP_REORDER_INS', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.SP_REORDER_INS;
END

IF OBJECT_ID('dbo.GETSCHEMEPG_SUMMARY', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETSCHEMEPG_SUMMARY;
END

IF OBJECT_ID('dbo.SP_REORDER_SAMEINSNOPERMONTH', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.SP_REORDER_SAMEINSNOPERMONTH;
END


IF OBJECT_ID('dbo.INSERT_ERROR_LOG', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.INSERT_ERROR_LOG;
END


IF OBJECT_ID('dbo.GETALLRATE', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETALLRATE;
END


IF OBJECT_ID('dbo.INSERTUSERMOBDET', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.INSERTUSERMOBDET;
END


IF OBJECT_ID('dbo.POSTAPPROVAL', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.POSTAPPROVAL;
END



IF OBJECT_ID('dbo.GETDUEDET', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETDUEDET;
END


IF OBJECT_ID('dbo.APPCUSTOMERS', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.APPCUSTOMERS;
END

IF OBJECT_ID('dbo.GETSCHEMEPGRECORDS', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETSCHEMEPGRECORDS;
END


IF OBJECT_ID('dbo.ACCOUNTCREATE', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.ACCOUNTCREATE;
END


IF OBJECT_ID('dbo.GETHOURSTRANS', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETHOURSTRANS;
END


IF OBJECT_ID('dbo.GETPAYMENTCOUNTS', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETPAYMENTCOUNTS;
END

IF OBJECT_ID('dbo.GETVERSIONCOUNT', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETVERSIONCOUNT;
END

IF OBJECT_ID('dbo.GET_GOLDRATE', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_GOLDRATE;
END

IF OBJECT_ID('dbo.GETDUEDET_RECORDS', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETDUEDET_RECORDS;
END

IF OBJECT_ID('dbo.GET_NOSCHEME_CUSTOMERS', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_NOSCHEME_CUSTOMERS;
END

IF OBJECT_ID('dbo.GETTRANSFERSYNCCOUNT', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETTRANSFERSYNCCOUNT;
END

IF OBJECT_ID('dbo.GETCLOSEDSCHEMESDET', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETCLOSEDSCHEMESDET;
END

IF OBJECT_ID('dbo.GET_APPCUSTOMERS_REPORT', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_APPCUSTOMERS_REPORT;
END

IF OBJECT_ID('dbo.GETCUSTDATAFRGRID', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETCUSTDATAFRGRID;
END

IF OBJECT_ID('dbo.GET_RECEIPT_DET', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_RECEIPT_DET;
END

IF OBJECT_ID('dbo.GETPAYMENTDETAILS', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GETPAYMENTDETAILS;
END

IF OBJECT_ID('dbo.SP_INSERTNOTIFICATIONDATA', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.SP_INSERTNOTIFICATIONDATA;
END

IF OBJECT_ID('dbo.SP_INSERTFEEDBACK', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.SP_INSERTFEEDBACK;
END

IF OBJECT_ID('dbo.INSERTPERSONALINFOAPPROVAL', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.INSERTPERSONALINFOAPPROVAL;
END

IF OBJECT_ID('dbo.GET_LEDGER_DET', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_LEDGER_DET;
END

IF OBJECT_ID('dbo.JOINSCHEME_GETSCHEMES', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.JOINSCHEME_GETSCHEMES;
END

IF OBJECT_ID('dbo.GET_BONUS_DET', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_BONUS_DET;
END

IF OBJECT_ID('dbo.GET_BONUSWT_DET', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_BONUSWT_DET;
END

IF OBJECT_ID('dbo.GET_DIGI_DATA', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_DIGI_DATA;
END

IF OBJECT_ID('dbo.GET_LEDGER_SUM', 'P') IS NOT NULL
BEGIN
DROP PROCEDURE dbo.GET_LEDGER_SUM;
END

";


                List<string> spCommands = new List<string>()
{
@"
CREATE PROCEDURE [dbo].[INSERTUSERDETAIL]  
(  
@COSTID VARCHAR(100),  
@MOBILENO VARCHAR(50),  
@EMAIL VARCHAR(100),  
@PWD VARCHAR(100),  
@PNAME VARCHAR(500)  
)  
AS   
BEGIN  
BEGIN TRY  
DECLARE @DATE SMALLDATETIME;   
DECLARE @CLOUDTIME VARCHAR(1);  
SELECT @CLOUDTIME = CTLTEXT FROM SOFTCONTROL WHERE ctlId = 'CLOUDTIME';   
IF @CLOUDTIME = 'Y'  
SELECT @DATE = CONVERT(SMALLDATETIME, DATEADD(HOUR, 12, DATEADD(MINUTE, 30, GETDATE())));  
ELSE  
SELECT @DATE = CONVERT(SMALLDATETIME, GETDATE());  
DECLARE @QRY VARCHAR(8000);  
DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR, @DATE, 102);  
DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR, @DATE, 108);  
DECLARE @ROWID VARCHAR(30);  
BEGIN /*SNO CREATE*/  
DECLARE @SNO VARCHAR(10);  
DECLARE @TABLENAME VARCHAR(50);  
SET @TABLENAME = 'USERDETAIL';  
IF (SELECT TOP 1 COUNT(1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND UPDATED = @UPDATED) = 0  
BEGIN   
SET @SNO = 1;  
INSERT INTO SNOCREATOR (TABLENAME, [VALUE], UPDATED) VALUES(@TABLENAME, @SNO, @UPDATED);  
END   
ELSE  
BEGIN  
SELECT @SNO = CONVERT(VARCHAR, CONVERT(INT, [VALUE]) + 1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND UPDATED = @UPDATED;  
UPDATE SNOCREATOR SET [VALUE] = @SNO WHERE TABLENAME = @TABLENAME AND UPDATED = @UPDATED;  
END  
SET @ROWID = RIGHT('00' + CONVERT(VARCHAR, YEAR(@DATE)), 2) +  
RIGHT('00' + CONVERT(VARCHAR, MONTH(@DATE)), 2) +  
RIGHT('00' + CONVERT(VARCHAR, DAY(@DATE)), 2) + RIGHT('0000' + @SNO, 4);  
END  
PRINT 'USERDETAIL INSERT';  
SELECT @QRY = 'INSERT INTO USERDETAIL';  
SELECT @QRY = @QRY + CHAR(13) + ' (';  
SELECT @QRY = @QRY + CHAR(13) + ' ROWID';  
SELECT @QRY = @QRY + CHAR(13) + ' ,UMOBILENO';  
SELECT @QRY = @QRY + CHAR(13) + ' ,MOBILENO';  
SELECT @QRY = @QRY + CHAR(13) + ' ,EMAILID';  
SELECT @QRY = @QRY + CHAR(13) + ' ,PNAME';  
SELECT @QRY = @QRY + CHAR(13) + ' ,UPDATED';  
SELECT @QRY = @QRY + CHAR(13) + ' ,UPTIME';  
SELECT @QRY = @QRY + CHAR(13) + ' ) ';  
SELECT @QRY = @QRY + CHAR(13) + 'VALUES ';  
SELECT @QRY = @QRY + CHAR(13) + ' (';  
SELECT @QRY = @QRY + CHAR(13) + ' ''' + @ROWID + ''' ';  
SELECT @QRY = @QRY + CHAR(13) + ' ,'''+ @MOBILENO + ''' ';  
SELECT @QRY = @QRY + CHAR(13) + ' ,'''+ @MOBILENO + ''' ';  
SELECT @QRY = @QRY + CHAR(13) + ' ,'''+ @EMAIL + '''';  
SELECT @QRY = @QRY + CHAR(13) + ' ,'''+ @PNAME + '''';  
SELECT @QRY = @QRY + CHAR(13) + ' ,'''+ @UPDATED + ''' ';  
SELECT @QRY = @QRY + CHAR(13) + ' ,'''+ @UPTIME + ''' ';  
SELECT @QRY = @QRY + CHAR(13) + ' )';  
PRINT @QRY;  
EXEC (@QRY);  
END TRY  
BEGIN CATCH  
DECLARE @ERRORMESSAGE AS VARCHAR(8000);  
DECLARE @ERRORDATE AS VARCHAR(500);  
SET @ERRORMESSAGE = ISNULL(ERROR_MESSAGE(), '');  
PRINT @ERRORMESSAGE;  
SET @ERRORDATE = GETDATE();  
EXEC [INSERT_ERROR_LOG]  
@ERRORTRANID = '0',  
@ERRORTIME = @ERRORDATE,  
@ERRORQRY = '',  
@ERRORMESSAGE = @ERRORMESSAGE;  
RAISERROR(@ERRORMESSAGE, 16, 1);  
END CATCH  
END

",


@"
CREATE PROCEDURE [dbo].[INSERTUSERMASTER]    
(    
@COSTID VARCHAR(100)    
,@MOBILENO VARCHAR(50)    
,@EMAIL VARCHAR(100)    
,@PWD VARCHAR(100)    
,@PNAME VARCHAR(500)    
)    
AS     
BEGIN    
BEGIN TRY    
DECLARE @DATE SMALLDATETIME     
DECLARE @CLOUDTIME VARCHAR(1)    
SELECT @CLOUDTIME =  ctlText FROM SOFTCONTROL WHERE ctlId = 'CLOUDTIME'     
IF @CLOUDTIME = 'Y'    
SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))    
ELSE    
SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())    
DECLARE @QRY VARCHAR(8000)    
DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR,@DATE,102)    
DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)    
DECLARE @ROWID VARCHAR(30)    
BEGIN /*SNO CREATE*/    
DECLARE @SNO VARCHAR(10)    
DECLARE @TABLENAME VARCHAR(50)    
SET @TABLENAME = 'USERMASTER'    
IF (SELECT TOP 1 COUNT(1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND  UPDATED = @UPDATED) = 0    
BEGIN     
SET @SNO = 1    
INSERT INTO SNOCREATOR (TABLENAME,[VALUE],UPDATED) VALUES(@TABLENAME,@SNO,@UPDATED)    
END     
ELSE    
BEGIN    
SELECT @SNO = CONVERT(VARCHAR,CONVERT(INT,[VALUE])+1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND  UPDATED = @UPDATED    
UPDATE SNOCREATOR SET [VALUE] = @SNO WHERE TABLENAME = @TABLENAME AND  UPDATED = @UPDATED     
END    
SET @ROWID = RIGHT('00'+CONVERT(VARCHAR,YEAR(@DATE)),2)+    
RIGHT('00'+CONVERT(VARCHAR,MONTH(@DATE)),2)+    
RIGHT('00'+CONVERT(VARCHAR,DAY(@DATE)),2)+RIGHT('0000'+@SNO,4)    
END    
PRINT 'USERMASTER'    
SELECT @QRY= ' INSERT INTO USERMASTER'    
SELECT @QRY=@QRY+CHAR(13)+ ' ('    
SELECT @QRY=@QRY+CHAR(13)+ ' COSTID'    
SELECT @QRY=@QRY+CHAR(13)+ ' ,ROWID'    
SELECT @QRY=@QRY+CHAR(13)+ ' ,MOBILENO'    
SELECT @QRY=@QRY+CHAR(13)+ ' ,PWD'    
SELECT @QRY=@QRY+CHAR(13)+ ' ,ACTIVE'    
SELECT @QRY=@QRY+CHAR(13)+ ' ,EMAIL'    
SELECT @QRY=@QRY+CHAR(13)+ ' ) '    
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '    
SELECT @QRY=@QRY+CHAR(13)+ ' ('    
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@COSTID+''' '    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ROWID+''' '    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MOBILENO+''''    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PWD+''''    
SELECT @QRY=@QRY+CHAR(13)+ ' ,''Y'' '   
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@EMAIL+''''     
SELECT @QRY=@QRY+CHAR(13)+ ' )'    
PRINT @QRY    
EXEC (@QRY)    
END TRY    
BEGIN CATCH    
DECLARE @ERRORMESSAGE AS VARCHAR(8000)    
DECLARE @ERRORDATE AS VARCHAR(500)    
SET @ERRORMESSAGE =  ISNULL(ERROR_MESSAGE(),'')    
PRINT @ERRORMESSAGE    
SET @ERRORDATE = GETDATE()    
EXEC [INSERT_ERROR_LOG]    
@ERRORTRANID = '0'    
,@ERRORTIME = @ERRORDATE    
,@ERRORQRY = ''    
,@ERRORMESSAGE = @ERRORMESSAGE    
RAISERROR(@ERRORMESSAGE,16,1)    
END CATCH    
END
", 


@"
CREATE PROCEDURE [DBO].[GET_ONEWEEK_RATE]        
AS        
BEGIN   
DECLARE @QRY VARCHAR(8000)  
SELECT @QRY= 'SELECT CONVERT(VARCHAR(6),RDATE,106)DAYS,MAX(GRATE)GRATE,MAX(SRATE)SRATE FROM('    
SELECT @QRY=@QRY+CHAR(13)+ 'SELECT RDATE,(CASE WHEN METALID=''G'' THEN MAX(SRATE) ELSE 0 END)GRATE'   
SELECT @QRY=@QRY+CHAR(13)+ ',(CASE WHEN METALID=''S'' THEN MAX(SRATE) ELSE 0 END)SRATE'    
SELECT @QRY=@QRY+CHAR(13)+ 'FROM RATEMAST WHERE RDATE IN (SELECT DISTINCT TOP 7 RDATE FROM RATEMAST ORDER BY RDATE DESC)'    
SELECT @QRY=@QRY+CHAR(13)+ 'AND METALID IN (''G'',''S'') AND PURITY=''91.6'''    
SELECT @QRY=@QRY+CHAR(13)+ 'GROUP BY RDATE,METALID)X GROUP BY RDATE'    
SELECT @QRY=@QRY+CHAR(13)+ 'ORDER BY RDATE'
PRINT @QRY
EXEC (@QRY)
END
",


@"                         

CREATE PROCEDURE [DBO].[GET_ONEMONTH_RATE]        
AS        
BEGIN   
DECLARE @QRY VARCHAR(8000)  
SELECT @QRY= 'SELECT CONVERT(VARCHAR(6),RDATE,106)DAYS,MAX(GRATE)GRATE,MAX(SRATE)SRATE FROM('    
SELECT @QRY=@QRY+CHAR(13)+ 'SELECT RDATE,(CASE WHEN METALID=''G'' THEN MAX(SRATE) ELSE 0 END)GRATE'   
SELECT @QRY=@QRY+CHAR(13)+ ',(CASE WHEN METALID=''S'' THEN MAX(SRATE) ELSE 0 END)SRATE'    
SELECT @QRY=@QRY+CHAR(13)+ 'FROM RATEMAST WHERE RDATE IN (SELECT DISTINCT TOP 7 RDATE FROM RATEMAST ORDER BY RDATE DESC)'    
SELECT @QRY=@QRY+CHAR(13)+ 'AND METALID IN (''G'',''S'') AND PURITY=''91.6'''    
SELECT @QRY=@QRY+CHAR(13)+ 'GROUP BY RDATE,METALID)X GROUP BY RDATE'    
SELECT @QRY=@QRY+CHAR(13)+ 'ORDER BY RDATE'
PRINT @QRY
EXEC (@QRY)
END
                             
",


@"
CREATE PROCEDURE [DBO].[GET_SIXMONTH_RATE]                
AS                
BEGIN         
DECLARE @QRY VARCHAR(8000)      
SELECT @QRY= 'SELECT DAYS,MAX(GRATE)GRATE,MAX(SRATE)SRATE FROM( '               
SELECT @QRY=@QRY+CHAR(13)+ 'SELECT DATENAME(MONTH, RDATE)DAYS,MONTH(RDATE)MNTH,YEAR(RDATE) AS YR'             
SELECT @QRY=@QRY+CHAR(13)+ ',(CASE WHEN METALID=''G'' THEN MAX(SRATE) ELSE 0 END)GRATE'                
SELECT @QRY=@QRY+CHAR(13)+ ',(CASE WHEN METALID=''S'' THEN MAX(SRATE) ELSE 0 END)SRATE'                
SELECT @QRY=@QRY+CHAR(13)+ 'FROM RATEMAST WHERE RDATE'          
SELECT @QRY=@QRY+CHAR(13)+ ' >= DATEADD(MONTH, DATEDIFF(MONTH, 0, DATEADD(M, -5,'          
SELECT @QRY=@QRY+CHAR(13)+ 'CURRENT_TIMESTAMP)), 0)'              
SELECT @QRY=@QRY+CHAR(13)+ 'AND METALID IN (''G'',''S'') AND PURITY BETWEEN ''91'' AND ''92'' GROUP BY RDATE,METALID'                 
SELECT @QRY=@QRY+CHAR(13)+ ')X GROUP BY DAYS,MNTH,YR '                 
SELECT @QRY=@QRY+CHAR(13)+ 'ORDER BY YR ASC, MNTH ASC'          
PRINT @QRY      
EXEC (@QRY)      
END 
                         
",


@"
CREATE PROCEDURE [DBO].[GET_ONEYEAR_RATE]      
AS      
BEGIN        
DECLARE @QRY VARCHAR(8000) 
SELECT @QRY= 'SELECT DAYS,SUM(GRATE)GRATE,SUM(SRATE)SRATE FROM('        
SELECT @QRY=@QRY+CHAR(13)+ 'SELECT DATENAME(MONTH, RDATE)DAYS,MONTH(RDATE)MNTH'    
SELECT @QRY=@QRY+CHAR(13)+ ',(CASE WHEN METALID=''G'' THEN MAX(SRATE) ELSE 0 END)GRATE'        
SELECT @QRY=@QRY+CHAR(13)+ ',(CASE WHEN METALID=''S'' THEN MAX(SRATE) ELSE 0 END)SRATE'        
SELECT @QRY=@QRY+CHAR(13)+ 'FROM RATEMAST WHERE YEAR(RDATE)=''2022'''         
SELECT @QRY=@QRY+CHAR(13)+ 'AND METALID IN (''G'',''S'') AND PURITY BETWEEN ''91'' AND ''92'' GROUP BY RDATE,METALID'         
SELECT @QRY=@QRY+CHAR(13)+ ')X GROUP BY DAYS,MNTH '       
SELECT @QRY=@QRY+CHAR(13)+ 'ORDER BY MNTH'         
PRINT @QRY  
EXEC (@QRY)  
END
                  
",


@"

CREATE  PROCEDURE [dbo].[GETGOLDRATE]                                    
AS                                     
BEGIN                        
DECLARE @QRY VARCHAR(8000)                      
SELECT @QRY= 'SELECT  SUM(G18RATE) G18RATE,SUM(G22RATE) G22RATE,SUM(G24RATE) G24RATE,SUM(G22RATE) GRATE, SUM(SRATE) SRATE, SUM(PRATE) PRATE,COSTID,UPTIME FROM('                    
SELECT @QRY=@QRY+CHAR(13)+ 'SELECT ISNULL(CASE WHEN METALID = ''G'' AND PURITY=''75'' THEN SRATE  END,0) AS G18RATE'                            
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''G'' AND PURITY=''91.6'' THEN SRATE  END,0) AS G22RATE'                        
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''G'' AND PURITY=''100''  THEN SRATE  END,0) AS G24RATE '                 
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''G'' AND PURITY=''91.6'' THEN SRATE  END,0) AS GRATE'                        
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''S''  THEN SRATE  END,0) AS SRATE '                               
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''P'' AND PURITY=''95'' THEN SRATE  END,0) AS PRATE '                               
SELECT @QRY=@QRY+CHAR(13)+ ',COSTID'             
SELECT @QRY=@QRY+CHAR(13)+ ',FORMAT(DATEADD(SECOND, DATEDIFF(SECOND, 0, CAST(UPTIME AS TIME)), CAST(UPDATED AS DATETIME)),''dd/MM/yyyy hh:mm:ss tt'') AS UPTIME'                
SELECT @QRY=@QRY+CHAR(13)+ 'FROM RATEMAST AS M '                               
SELECT @QRY=@QRY+CHAR(13)+ 'WHERE RATEGROUP = (SELECT MAX(RATEGROUP) FROM RATEMAST)'                                
SELECT @QRY=@QRY+CHAR(13)+ 'AND METALID IN(''G'',''S'',''P'')'                                
SELECT @QRY=@QRY+CHAR(13)+ 'AND PURITY IN (''75'',''91.6'',''100'') '                               
SELECT @QRY=@QRY+CHAR(13)+ ')X'                                
SELECT @QRY=@QRY+CHAR(13)+ 'GROUP BY COSTID,UPTIME'                          
PRINT @QRY                      
EXEC (@QRY)                      
END 
",


@"
                            
create PROCEDURE [DBO].[INSERTSCHEMETRAN]                              
(                              
@COSTID VARCHAR(2)                              
,@GROUPCODE VARCHAR(50)                              
,@REGNO VARCHAR(50)                              
,@AMOUNT VARCHAR(50)                              
,@WEIGHT VARCHAR(50)                              
,@SWEIGHT VARCHAR(50)                              
,@GRSWT VARCHAR(50)                              
,@RATE VARCHAR(50)                              
,@SRATE VARCHAR(50)                              
,@ACCODE VARCHAR(50)                              
,@MODEPAY VARCHAR(50)                              
,@INSTALLMENT VARCHAR(50)                              
,@REMARKS VARCHAR(50)                              
,@TRANID VARCHAR(100)                              
,@PAYMENTID VARCHAR(100)                              
,@SYSTEMID VARCHAR(100) =''                             
)                              
AS                               
BEGIN                
                                                   
BEGIN TRY                              
PRINT '1'     
IF ISNULL(@SYSTEMID, '') = ''
SET @SYSTEMID = 'APP'
--IF ISNULL(@COSTID,'')=''          
SELECT @COSTID=COSTID FROM SCHEMEMAST WHERE GROUPCODE=''+@GROUPCODE+'' AND REGNO=''+@REGNO+''          
DECLARE @DATE SMALLDATETIME                               
DECLARE @CLOUDTIME VARCHAR(1)                              
SELECT @CLOUDTIME =  CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'CLOUDTIME'                               
PRINT '2'                              
IF @CLOUDTIME = 'Y'                              
SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,13,DATEADD(MINUTE,30,GETDATE())))                              
ELSE                              
SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())                              
PRINT '3'                              
DECLARE @QRY VARCHAR(8000)                
PRINT 'NEWLY'               
DECLARE @UPDATED VARCHAR(12)                
-- = CONVERT(VARCHAR,@DATE,102)                              
SELECT @UPDATED=REPLACE(CONVERT(VARCHAR,TRANDATE,102),'.','-') FROM SCHEMEPG WHERE TRANID=''+@TRANID+''                 
PRINT @UPDATED                
DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)                              
DECLARE @ROWID VARCHAR(30)                              
DECLARE @RECEIPTNO VARCHAR(20)                              
DECLARE @CANCEL VARCHAR(1)                              
DECLARE @ENTREFNO VARCHAR(20)                              
DECLARE @BOOKNO VARCHAR(20)                              
DECLARE @GENERATE VARCHAR(20)='USER'            
IF @REMARKS='ADMIN'            
SET @GENERATE='ADMIN'                              
BEGIN /*SNO CREATE*/                              
PRINT '4'                              
DECLARE @SNO VARCHAR(10)                              
DECLARE @TABLENAME VARCHAR(50)                 
SET @TABLENAME = 'SCHEMETRAN'               
                                                         
/*(SELECT TOP 1 COUNT(1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE) )*/              
IF 0 = 0                              
BEGIN                               
PRINT '5'                              
--SET @SNO = 1                              
--INSERT INTO SNOCREATOR (TABLENAME,[VALUE],UPDATED) VALUES(@TABLENAME,@SNO,@UPDATED)                              
END                               
ELSE                              
BEGIN                               
PRINT '6'                              
--SELECT @SNO = CONVERT(VARCHAR,CONVERT(INT,[VALUE])+1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE)                              
--UPDATE SNOCREATOR SET [VALUE] = @SNO WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE)                               
END              
--SET @ROWID = RIGHT('00'+CONVERT(VARCHAR,YEAR(@DATE)),2) +               
--(RIGHT('00'+CONVERT(VARCHAR,MONTH(@DATE)),2) ) +                              
--RIGHT('00000'+@SNO,4)                              
END                         
                                        
SET @ROWID = 'IN' +CONVERT(VARCHAR,@REGNO)+ RIGHT('00'+CONVERT(VARCHAR,YEAR(@DATE)),2) +                              
(RIGHT('00'+CONVERT(VARCHAR,MONTH(@DATE)),2) ) +                              
RIGHT('00000'+@TRANID,5)                 
PRINT @ROWID              
                                        
TRANNO:                               
DECLARE @CNT AS INT                              
DECLARE @CHECK AS INT                              
SELECT @CNT = ISNULL(CTLTEXT,0) FROM SOFTCONTROL WHERE CTLID = 'RECEIPTNO'                    
PRINT 'COUNT RECEIPTNO'+ LTRIM(@CNT)              
SELECT @CHECK = COUNT(*) FROM SCHEMETRAN WHERE RDATE = ''+@DATE+'' AND RECEIPTNO = @CNT AND COSTID = ''+@COSTID+''              
IF @CHECK > 0                              
BEGIN                              
PRINT 'RECEIPTNO CHECK'                              
PRINT @CNT     
--SET @SYSTEMID='APP'    
SET @CNT = @CNT + 1                               
UPDATE SOFTCONTROL SET CTLTEXT = @CNT WHERE CTLID = 'RECEIPTNO'                              
GOTO TRANNO                              
END                              
ELSE                              
BEGIN                               
PRINT 'RECEIPTNO UPDATE'                              
PRINT @CNT                              
UPDATE SOFTCONTROL SET CTLTEXT = @CNT+1 WHERE CTLID = 'RECEIPTNO'                              
SET @RECEIPTNO = @CNT+1                              
END                     
                                                
ENTREFNO:                              
DECLARE @CNT2 AS VARCHAR(50)                              
DECLARE @CHECK2 AS VARCHAR(50)                              
SELECT @CNT2 = ISNULL(CTLTEXT,0) FROM SOFTCONTROL WHERE CTLID = 'ENTREFNO'                              
SELECT @CHECK2 = COUNT(*) FROM SCHEMETRAN WHERE RDATE = ''+@DATE+'' AND  ENTREFNO = ''+@CNT2+'' AND COSTID = ''+@COSTID+''                             
IF @CHECK2 > 0                              
BEGIN                              
PRINT 'ENTREFNO CHECK'                              
PRINT @CNT2                              
SET @CNT2 = @CNT2+1                               
UPDATE SOFTCONTROL SET CTLTEXT = @CNT2 WHERE CTLID = 'ENTREFNO'                              
GOTO ENTREFNO                              
END                              
ELSE                              
BEGIN                               
PRINT 'ENTREFNO UPDATE'                              
PRINT @CNT2                              
UPDATE SOFTCONTROL SET CTLTEXT = @CNT2+1 WHERE CTLID = 'ENTREFNO'                              
SET @ENTREFNO = @CNT2                              
END                              
                                                         
SET @CANCEL = ''                              
SET @BOOKNO = ''                              
PRINT 'SCHEMETRAN INSERT'                              
SELECT @QRY= ' INSERT INTO SCHEMETRAN'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ('                              
SELECT @QRY=@QRY+CHAR(13)+ ' ROWID'                              
SELECT @QRY=@QRY+CHAR(13)+ ', COSTID'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,GROUPCODE'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,REGNO'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,AMOUNT'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,WEIGHT'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,SWEIGHT'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,GRSWT'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,RATE'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,SRATE'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,RECEIPTNO'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,RDATE'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,ACCODE'                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,MODEPAY'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,CANCEL'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,INSTALLMENT'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,REMARKS'     
SELECT @QRY=@QRY+CHAR(13)+ ' ,ENTREFNO'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,BOOKNO'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,SYSTEMID'                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPDATETIME'                
SELECT @QRY=@QRY+CHAR(13)+ ' ) '                              
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                              
SELECT @QRY=@QRY+CHAR(13)+ ' ('                              
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@ROWID+''' '                              
SELECT @QRY=@QRY+CHAR(13)+ ','''+@COSTID+''' '                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@GROUPCODE+''' '                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@REGNO+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@AMOUNT+''''                               
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@WEIGHT+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SWEIGHT+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@GRSWT+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@RATE+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SRATE+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@RECEIPTNO+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ACCODE+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MODEPAY+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@CANCEL+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@INSTALLMENT+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@REMARKS+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ENTREFNO+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PAYMENTID+''''                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SYSTEMID+''''                
SELECT @QRY=@QRY+CHAR(13)+ ' ,GETDATE()'                              
SELECT @QRY=@QRY+CHAR(13)+ ' )'                  
PRINT @QRY                              
EXEC (@QRY)                              
                                                         
                                                         
PRINT 'PROBLEM 9'                              
PRINT 'SCHEMEPG UPDATE'                              
SELECT @QRY= ' UPDATE SCHEMEPG SET PAYMENTID = '''+@PAYMENTID+''',RESULT = ''SUCCESS'',STATUSCODE = ''0300'',GENERATE = '''+@GENERATE+'''  ,RECEIPTNO='''+@RECEIPTNO+''',ENTREFNO='''+@ENTREFNO+'''  '                          
SELECT @QRY=@QRY+CHAR(13)+ ' WHERE TRANID = '''+@TRANID+''' AND GROUPCODE = '''+@GROUPCODE+''' AND REGNO = '''+@REGNO+''' '                              
PRINT @QRY                              
EXEC (@QRY)                              
                                                    
SELECT @QRY= 'DELETE FROM PERSONALINFO  WHERE PERSONALID = '''+@TRANID+''' AND COSTID=''ZZ'''                           
PRINT @QRY                          
EXEC (@QRY)                       
                                                    
SELECT @RECEIPTNO AS RECEIPTNO,@ENTREFNO AS ENTREFNO                              
END TRY                              
BEGIN CATCH                              
DECLARE @ERRORMESSAGE AS VARCHAR(8000)                              
DECLARE @ERRORDATE AS VARCHAR(500)                              
SET @ERRORMESSAGE =  ISNULL(ERROR_MESSAGE(),'')                              
PRINT @ERRORMESSAGE                              
SET @ERRORDATE = GETDATE()                              
EXEC [INSERT_ERROR_LOG]                @ERRORTRANID = '0'                              
,@ERRORTIME = @ERRORDATE                              
,@ERRORQRY = ''                              
,@ERRORMESSAGE = @ERRORMESSAGE                              
RAISERROR(@ERRORMESSAGE,16,1)                              
END CATCH                              
END 

",


@"  
    
                  
CREATE PROCEDURE [dbo].[INSERTSCHEMEMAST]                                          
(                                          
@NEWCUSTOMER VARCHAR(1)                                          
,@COSTID VARCHAR(2)                                          
,@COMPANYID VARCHAR(10)                                          
,@SCHEMEID VARCHAR(10)                                          
,@TITLE VARCHAR(10)                                          
,@INITIAL VARCHAR(10)                                          
,@PNAME VARCHAR(50)                                          
,@SNAME VARCHAR(50)                                          
,@DOORNO VARCHAR(50)                                          
,@ADDRESS1 VARCHAR(50)                                          
,@ADDRESS2 VARCHAR(50)                                          
,@AREA VARCHAR(30)                                          
,@CITY VARCHAR(30)                                          
,@STATE VARCHAR(30)                                          
,@COUNTRY VARCHAR(30)                                          
,@PINCODE VARCHAR(7)                                          
,@PHONERES VARCHAR(30)                                          
,@MOBILE VARCHAR(30)                                          
,@EMAIL VARCHAR(75)                                          
,@FAX VARCHAR(30)                                          
,@PHONERES2 VARCHAR(30)                                          
,@MOBILE2 VARCHAR(30)                                          
,@STDCODE1 VARCHAR(10)                                          
,@STDCODE2 VARCHAR(10)                                          
,@DOB VARCHAR(15)                                          
,@ANNIVERSARY_DATE VARCHAR(15)                                          
,@ACTIVE VARCHAR(1)                                          
,@APPVER VARCHAR(50)                                          
,@TEMPOTP  VARCHAR(50)                                          
,@AMOUNT VARCHAR(50)                                          
,@WEIGHT VARCHAR(50)                                          
,@SWEIGHT VARCHAR(50)                                          
,@GRSWT VARCHAR(50)                                          
,@RATE VARCHAR(50)                                          
,@SRATE VARCHAR(50)                                          
,@ACCODE VARCHAR(50)                                          
,@MODEPAY VARCHAR(50)                                          
,@INSTALLMENT VARCHAR(50)                                          
,@REMARKS VARCHAR(50)                                          
,@TRANID VARCHAR(100)                                          
,@PAYMENTID VARCHAR(100)                                          
)                                          
AS                                           
BEGIN                                          
BEGIN TRY                                          
DECLARE @DATE SMALLDATETIME                                     
DECLARE @CLOUDTIME VARCHAR(1)                                          
DECLARE @SYSTEMID VARCHAR(50)                                
SELECT @CLOUDTIME =  CTLTEXT FROM SOFTCONTROL WHERE ctlId = 'CLOUDTIME'                                           
IF @CLOUDTIME = 'Y'                                          
SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                          
ELSE                                          
SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())                                          
DECLARE @QRY VARCHAR(8000)                                          
DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR,@DATE,102)                                  
SELECT @UPDATED=REPLACE(CONVERT(VARCHAR,TRANDATE,102),'.','-') FROM SCHEMEPG WHERE TRANID=''+@TRANID+''                                                       
SELECT @SYSTEMID=SYSTEMID FROM SCHEMEPG WHERE TRANID=''+@TRANID+''              
DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)                                          
DECLARE @ROWID VARCHAR(30)                    
DECLARE @RECEIPTNO VARCHAR(20)                                          
DECLARE @ENTREFNO VARCHAR(20)                               
DECLARE @CANCEL VARCHAR(1)                                  
DECLARE @BOOKNO VARCHAR(20)                    
SET @CANCEL = ''                       
SET @BOOKNO = ''                                    
IF LEFT(@TRANID,1)='S'                            
BEGIN                            
SET @ACTIVE='N'                            
SET @INSTALLMENT='1'                            
END                            
IF @ACCODE ='ONLINE'                                
SET @ACCODE ='WEB'                                
--IF @COSTID =''                                      
SET @COSTID='IN'                                
BEGIN /*SNO CREATE*/                                    
DECLARE @SNO VARCHAR(10)                                          
DECLARE @TABLENAME VARCHAR(50)                                          
SET @TABLENAME = 'SCHEMETRAN'                                          
IF (SELECT TOP 1 COUNT(1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE) ) = 0                                          
BEGIN                                           
SET @SNO = 1                                          
INSERT INTO SNOCREATOR (TABLENAME,[VALUE],UPDATED) VALUES(@TABLENAME,@SNO,@UPDATED)                                          
END                                           
ELSE                                          
BEGIN                                          
SELECT @SNO = CONVERT(VARCHAR,CONVERT(INT,[VALUE])+1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE)                                          
UPDATE SNOCREATOR SET [VALUE] = @SNO WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE)                                           
END                                          
SET @ROWID = RIGHT(@TRANID,4)+RIGHT('00'+CONVERT(VARCHAR,YEAR(@DATE)),2) +                                          
(RIGHT('00'+CONVERT(VARCHAR,MONTH(@DATE)),2) ) +                                          
RIGHT('00000'+@SNO,4)                                          
END                                          
TRANNO:                                           
DECLARE @CNT AS INT                                          
DECLARE @CHECK AS INT                                          
SELECT @CNT = ISNULL(CTLTEXT,0) FROM SOFTCONTROL WHERE CTLID = 'RECEIPTNO'                                          
SELECT @CHECK = COUNT(*) FROM SCHEMETRAN WHERE RDATE = ''+@DATE+'' AND RECEIPTNO = @CNT                                          
IF @CHECK > 0                                          
BEGIN                                  
PRINT 'RECEIPTNO CHECK'                                          
PRINT @CNT                                          
SET @CNT = @CNT + 1                                           
UPDATE SOFTCONTROL SET CTLTEXT = @CNT WHERE CTLID = 'RECEIPTNO'                                          
GOTO TRANNO                                          
END                                          
ELSE                                          
BEGIN                                           
PRINT 'RECEIPTNO UPDATE'                                          
PRINT @CNT                                          
UPDATE SOFTCONTROL SET CTLTEXT = @CNT+1 WHERE CTLID = 'RECEIPTNO'                                          
SET @RECEIPTNO = @CNT+1                                          
END                                          
ENTREFNO:                                          
DECLARE @CNT2 AS VARCHAR(50)                                          
DECLARE @CHECK2 AS VARCHAR(50)                                          
SELECT @CNT2 = ISNULL(CTLTEXT,0) FROM SOFTCONTROL WHERE CTLID = 'ENTREFNO'                                          
SELECT @CHECK2 = COUNT(*) FROM SCHEMETRAN WHERE  RDATE = ''+@DATE+'' AND ENTREFNO = ''+@CNT2+''                                          
IF @CHECK2 > 0                           
BEGIN                                       
PRINT 'ENTREFNO CHECK'                                          
PRINT @CNT2                                          
SET @CNT2 = @CNT2+1                                        UPDATE SOFTCONTROL SET CTLTEXT = @CNT2 WHERE CTLID = 'ENTREFNO'                                          
GOTO ENTREFNO                                          
END                                          
ELSE                                    BEGIN                                           
PRINT 'ENTREFNO UPDATE'                                          
PRINT @CNT2                                          
UPDATE SOFTCONTROL SET CTLTEXT = @CNT2+1 WHERE CTLID = 'ENTREFNO'                                          
SET @ENTREFNO = @CNT2                                          
END                                          
/*GET GROUPCODE, REGNO*/                                          
DECLARE @GROUPCODEFORALLAMOUNT VARCHAR(1)                                          
DECLARE @GROUPCODE AS VARCHAR(10)                                   
DECLARE @REGNO AS VARCHAR(10)                                          
DECLARE @CHECKREGNO AS INT   
  
SELECT @GROUPCODEFORALLAMOUNT = GROUPCODEFORALLAMOUNT FROM SCHEME WHERE SCHEMEID = ''+@SCHEMEID+''                                           
PRINT 'GROUPCODEFORALLAMOUNT' + @GROUPCODEFORALLAMOUNT                                          
IF @GROUPCODEFORALLAMOUNT = 'Y'                                          
BEGIN                                            
SELECT @GROUPCODE = GROUPCODE, @REGNO = REGNO + 1 FROM SCHEME WHERE SCHEMEID = ''+@SCHEMEID+''                                
PRINT @GROUPCODE                                          
PRINT @REGNO                                          
END                                          
ELSE                                          
BEGIN                                          
SELECT @GROUPCODE= GROUPCODE, @REGNO = CURRENTREGNO + 1 FROM INSAMOUNT WHERE AMOUNT=@AMOUNT AND SCHEMEID IN (SELECT SCHEMEID FROM SCHEME WHERE SCHEMEID = ''+@SCHEMEID+''   )                                          
END                                          
GETREGNO:                                          
SELECT  @CHECKREGNO = COUNT(*) FROM SCHEMETRAN WHERE GROUPCODE = ''+@GROUPCODE+'' AND REGNO = ''+@REGNO+''                                          
IF @CHECKREGNO > 0                                          
BEGIN                                           
SET @REGNO = @REGNO + 1                                          
GOTO GETREGNO                                          
END                                          
ELSE                                          
BEGIN                                          
IF @GROUPCODEFORALLAMOUNT = 'Y'                                          
UPDATE SCHEME SET REGNO = ''+@REGNO+''  WHERE SCHEMEID = ''+@SCHEMEID+''                                          
ELSE                                          
UPDATE INSAMOUNT SET CurrentRegNo = ''+@REGNO+'' WHERE  AMOUNT=@AMOUNT AND SCHEMEID IN (SELECT SCHEMEID FROM SCHEME WHERE SCHEMEID = ''+@SCHEMEID+'' )                                          
END                                          
PRINT 'GROUPCODE ' + @GROUPCODE                                          
PRINT 'REGNO' + @REGNO                    
                     
--DECLARE @NEXTREGNO AS INT                  
--SELECT @NEXTREGNO= COALESCE(MAX(REGNO), 0) + 1 FROM SCHEMEMAST  WHERE SCHEMEID=@SCHEMEID AND COSTID=@COMPANYID               
--IF @NEXTREGNO <> @REGNO                  
--BEGIN                  
--PRINT 'TESTING PURPOSE'                  
--ROLLBACK TRANSACTION                  
--RAISERROR ('TRIGGER FROM DATABASE ERROR: SCHEMEREGNO MISMATCHNO SCHEMEMASTREGNO ', 16, 1)                  
--RETURN                   
--END                  
                     
                  
/*GET GROUPCODE, REGNO*/                                          
IF @NEWCUSTOMER = 'Y'                                          
BEGIN                                          
PRINT 'PERSONALINFO INSERT'                                          
SELECT @QRY= ' INSERT INTO PERSONALINFO'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                          
SELECT @QRY=@QRY+CHAR(13)+ ' COSTID'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,PERSONALID'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,TITLE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,INITIAL'                                   
SELECT @QRY=@QRY+CHAR(13)+ ' ,PNAME'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,SNAME'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,DOORNO'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,ADDRESS1'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,ADDRESS2'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,AREA'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,CITY'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,STATE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,COUNTRY'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,PINCODE'                                 
SELECT @QRY=@QRY+CHAR(13)+ ' ,PHONERES'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,MOBILE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,EMAIL'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,FAX'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPDATETIME'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,PHONERES2'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,MOBILE2'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,STDCODE1'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,STDCODE2'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,DOB'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,APPVER'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,ANNIVERSARY_DATE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ) '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                        
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@COSTID+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ROWID+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@TITLE+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@INITIAL+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PNAME+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SNAME+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@DOORNO+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ADDRESS1+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ADDRESS2+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@AREA+''''                   
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@CITY+''''                                     
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@STATE+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@COUNTRY+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PINCODE+''''        
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PHONERES+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MOBILE+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@EMAIL+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@FAX+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PHONERES2+''''                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MOBILE2+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@STDCODE1+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@STDCODE2+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@DOB+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@APPVER+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ANNIVERSARY_DATE+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' )'                                          
PRINT @QRY                                          
EXEC (@QRY)                                          
END             
               
            
PRINT 'SCHEMEMAST INSERT'                                          
SELECT @QRY= ' INSERT INTO SCHEMEMAST'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                              
SELECT @QRY=@QRY+CHAR(13)+ ' ROWID'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,COSTID'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,COMPANYID'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,SCHEMEID'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,GROUPCODE'                 
SELECT @QRY=@QRY+CHAR(13)+ ' ,REGNO'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,APPVER'                 
SELECT @QRY=@QRY+CHAR(13)+ ' ,ACTIVE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,PNAME'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,UMOBILENO'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,MOBILENO'                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPDATED'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPTIME'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,TEMPOTP'          
SELECT @QRY=@QRY+CHAR(13)+ ' ,JOINDATE'            
SELECT @QRY=@QRY+CHAR(13)+ ' ) '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                          
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@ROWID+''' '               
                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@COSTID+''' '                 
                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@COMPANYID+''' '              
PRINT @QRY              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SCHEMEID+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@GROUPCODE+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@REGNO+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@APPVER+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ACTIVE+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PNAME+''''           
IF @ACTIVE='N'                                       
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''''                                          
ELSE                            
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MOBILE+''''                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MOBILE2+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPTIME+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@TEMPOTP+''''          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''          
SELECT @QRY=@QRY+CHAR(13)+ ' )'                                          
PRINT @QRY                                          
EXEC (@QRY)              
               
            
PRINT 'PROBLEM 2'                                          
PRINT 'SCHEMETRAN INSERT'                                          
SELECT @QRY= ' INSERT INTO SCHEMETRAN'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                              
SELECT @QRY=@QRY+CHAR(13)+ ' ROWID'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,COSTID'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,GROUPCODE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,REGNO'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,AMOUNT'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,WEIGHT'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,SWEIGHT'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,GRSWT'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,RATE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,SRATE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,RECEIPTNO'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,RDATE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,ACCODE'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,MODEPAY'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,CANCEL'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,INSTALLMENT'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,REMARKS'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,ENTREFNO'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,BOOKNO'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPDATETIME,SYSTEMID'                                
SELECT @QRY=@QRY+CHAR(13)+ ' ) '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                          
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@ROWID+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@COSTID+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@GROUPCODE+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@REGNO+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@AMOUNT+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@WEIGHT+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SWEIGHT+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@GRSWT+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@RATE+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SRATE+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@RECEIPTNO+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ACCODE+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MODEPAY+''''                                  
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@CANCEL+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@INSTALLMENT+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@REMARKS+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ENTREFNO+''''                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PAYMENTID+''''                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,GETDATE()'                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SYSTEMID+''''                                
SELECT @QRY=@QRY+CHAR(13)+ ' )'                                          
PRINT @QRY                                          
EXEC (@QRY)                                          
PRINT 'PROBLEM 9'                                          
PRINT 'SCHEMEPG UPDATE'                                          
SELECT @QRY= ' UPDATE SCHEMEPG SET GROUPCODE = '''+@GROUPCODE+''',REGNO = '''+@REGNO+''',ENTREFNO = '''+@ENTREFNO+''',PAYMENTID = '''+@PAYMENTID+''',RESULT = ''SUCCESS'',STATUSCODE = ''0300'',GENERATE = ''USER'',RECEIPTNO='''+@RECEIPTNO+''' '            

  
    
            
              
                
                  
                    
                      
                        
                               
SELECT @QRY=@QRY+CHAR(13)+ ' WHERE TRANID = '''+@TRANID+''' '                                          
PRINT @QRY                                          
EXEC (@QRY)                                          
SELECT @GROUPCODE AS GROUPCODE, @REGNO AS REGNO, @RECEIPTNO AS RECEIPTNO, @ENTREFNO AS ENTREFNO                                          
END TRY                                          
BEGIN CATCH                                      DECLARE @ERRORMESSAGE AS VARCHAR(8000)                                          
DECLARE @ERRORDATE AS VARCHAR(500)                                          
SET @ERRORMESSAGE =  ISNULL(ERROR_MESSAGE(),'')                                          
PRINT @ERRORMESSAGE                                     
SET @ERRORDATE = GETDATE()                                          
EXEC [INSERT_ERROR_LOG]                                          
@ERRORTRANID = '0'                                          
,@ERRORTIME = @ERRORDATE                                          
,@ERRORQRY = ''                                          
,@ERRORMESSAGE = @ERRORMESSAGE                                          
RAISERROR(@ERRORMESSAGE,16,1)              
END CATCH                                          
END   

  
",

@"    
  
                   

",

@"

    
    
CREATE PROCEDURE [dbo].[INSERTSCHEMEPG]                                                      
(                                                      
 @GROUPCODE VARCHAR(50)                                                      
,@REGNO VARCHAR(50)                                                      
,@INSTALLMENT VARCHAR(50)                                                      
,@AMOUNT VARCHAR(50)                                                      
,@WEIGHT VARCHAR(50)                                                      
,@RATE VARCHAR(50)                                                                                  
,@UMOBILENO VARCHAR(50)                                                     
,@SCHEME VARCHAR(50)                                               
,@PNAME VARCHAR(100)                                            
,@DOORNO VARCHAR(100)                                            
,@ADDRESS1 VARCHAR(100)                                            
,@ADDRESS2 VARCHAR(100)                                            
,@AREA VARCHAR(100)                                            
,@CITY VARCHAR(100)                                            
,@STATE VARCHAR(100)                                            
,@PINCODE VARCHAR(100)                                            
,@MOBILE VARCHAR(100)                                            
,@EMAIL VARCHAR(100)              
,@IDPROOF VARCHAR(100)                          
,@IDPROOFNO VARCHAR(100)                
,@IDPROOFNO2 VARCHAR(100)    
,@COSTID VARCHAR(2)   
,@BANKNAME VARCHAR(50) =''                        
,@BRANCHNAME VARCHAR(50) =''                         
,@IFSCCODE VARCHAR(20)  =''                        
,@ACCOUNTNUMBER VARCHAR(60) =''               
,@DOB VARCHAR(100)  =''                                                               
,@DOA VARCHAR(100)  =''                                                                                          
,@COMPANYID varchar(10) =''                                          
,@INSDATE VARCHAR(500) =''                           
,@APPVERSION VARCHAR(10) =''                                        
,@SYSTEMID VARCHAR(500)  =''                                       
,@METALTYPE VARCHAR(1)  =''      
,@EMPID VARCHAR(10)  =''          
)                                                      
AS                                                       
BEGIN                                                      
 BEGIN  TRY                                                      
 PRINT '1'                                                      
 DECLARE @DATE SMALLDATETIME                                                       
 DECLARE @CLOUDTIME VARCHAR(1)                                                      
 SELECT @CLOUDTIME =  ctlText FROM SOFTCONTROL WHERE ctlId = 'CLOUDTIME'                                                       
 PRINT '2'                                                      
 IF @CLOUDTIME = 'Y'                                                    
  SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                                    
 ELSE                                                    
  SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                                     
 PRINT '3'                                                      
 DECLARE @QRY VARCHAR(8000)                                                      
 DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR,@DATE,102)                                                      
 DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)                                                      
 DECLARE @ROWID VARCHAR(30)                                                      
 DECLARE @RECEIPTNO VARCHAR(20)                                                      
 DECLARE @CANCEL VARCHAR(1)                                                      
 DECLARE @TRANID VARCHAR(20)                
 DECLARE @BOOKNO VARCHAR(20)                                                      
 DECLARE @CNT2 AS VARCHAR(50)                                                      
 DECLARE @CHECK2 AS VARCHAR(50)      
 DECLARE @WEIGHTLEDGER VARCHAR(1)    
 SET @TRANID = 'T'+LEFT(@UMOBILENO,4)+REPLACE(CONVERT(VARCHAR(50), GETDATE(), 5), '-', '')+REPLACE(CONVERT(VARCHAR(50), GETDATE(), 14), ':', '')                                            
 SET @CANCEL = ''              
 SET @BOOKNO = ''                                         
 --IF(CONVERT(INT,@INSTALLMENT)>1)                          
 --SET @COMPANYID = (SELECT COSTID FROM SCHEMEMAST WHERE GROUPCODE=''+@GROUPCODE+'' AND REGNO=''+@REGNO+'')                          
 BEGIN      
SELECT @WEIGHTLEDGER = WEIGHTLEDGER FROM SCHEME WHERE SCHEMEID = @SCHEME      
IF @WEIGHTLEDGER = 'Y'      
BEGIN      
SET @WEIGHT = CONVERT(VARCHAR, ROUND(CONVERT(NUMERIC(18, 3), @AMOUNT) / CONVERT(NUMERIC(18, 3), @RATE), 3))      
END      
ELSE      
BEGIN      
SET @WEIGHT = '0'      
END      
END                                       
 IF ISNULL(@SYSTEMID,'')=''                                    
 SET @SYSTEMID='APP'                              
 IF ISNULL(@COMPANYID,'')=''                 
 SET @COMPANYID=(SELECT TOP 1 COMPANYID FROM COMPANY)                        
  IF ISNULL(@GROUPCODE,'')=''                
 SET @INSTALLMENT='1'                
   PRINT '33'                         
 PRINT 'SCHEMEPG INSERT'                                                      
 SELECT @QRY= ' INSERT INTO SCHEMEPG'                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' ('                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' TRANID'                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' ,TRANDATE'                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,GROUPCODE'                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,REGNO'                                                   
 SELECT @QRY=@QRY+CHAR(13)+ ' ,INSTALLMENT'                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' ,AMOUNT'                                        
 SELECT @QRY=@QRY+CHAR(13)+ ' ,WEIGHT'                                     
 SELECT @QRY=@QRY+CHAR(13)+ ' ,RATE'                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' ,RECEIPTNO'                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' ,RESULT'                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' ,STATUSCODE'                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' ,GENERATE'                                                      
 SELECT @QRY=@QRY+CHAR(13)+ ' ,PAYMENTID'                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPTIME'                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,ACTUALTIME,UMOBILENO'                                                 
SELECT @QRY=@QRY+CHAR(13)+ ' ,SCHEMEID'                                           
SELECT @QRY=@QRY+CHAR(13)+ ' ,SYSTEMID'                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,APPVERSION'                             
SELECT @QRY=@QRY+CHAR(13)+ ' ,COMPANYID'                                           
SELECT @QRY=@QRY+CHAR(13)+ ' ,METALTYPE'      
SELECT @QRY=@QRY+CHAR(13)+ ' ,EMPID'   
SELECT @QRY=@QRY+CHAR(13)+ ' ,COSTID'  
SELECT @QRY=@QRY+CHAR(13)+ ' ) '                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                                    
SELECT @QRY=@QRY+CHAR(13)+ '  '''+@TRANID+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@GROUPCODE+''' '                                             
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@REGNO+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@INSTALLMENT+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@AMOUNT+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@WEIGHT+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@RATE+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,NULL '                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,''PENDING'' '                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''' '                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''' '                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''' '                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,NULL '                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPTIME+''' ,'''+@UMOBILENO+''''                                                  
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SCHEME+''' '                                         
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SYSTEMID+''' '                           
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@APPVERSION+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@COMPANYID+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@METALTYPE+''' '               
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@EMPID+''' '   
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@COSTID+''' '  
SELECT @QRY=@QRY+CHAR(13)+ ' )'                                            
PRINT @QRY                    
EXEC (@QRY)                          
 PRINT '4'                                           
/**/                                                
SELECT @QRY= ' INSERT INTO PERSONALINFO'                                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                                   
SELECT @QRY=@QRY+CHAR(13)+ ' PNAME'                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,DOORNO'                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,ADDRESS1'                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,ADDRESS2'                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,AREA'                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,CITY'                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,STATE'                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,PINCODE'                                     
SELECT @QRY=@QRY+CHAR(13)+ ' ,MOBILE'                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,EMAIL'                                               
SELECT @QRY=@QRY+CHAR(13)+ ' ,PERSONALID'                                                  
SELECT @QRY=@QRY+CHAR(13)+ ' ,COSTID'                                                  
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPDATETIME'                                               
SELECT @QRY=@QRY+CHAR(13)+ ' ,APPVER'                                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,DOB'                         
SELECT @QRY=@QRY+CHAR(13)+ ' ,ANNIVERSARY_DATE'                                                     
SELECT @QRY=@QRY+CHAR(13)+ ' ,IDPROOF'                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,IDPROOFNO'                 
SELECT @QRY=@QRY+CHAR(13)+ ' ,IDPROOFNO2'                
SELECT @QRY=@QRY+CHAR(13)+ ' ,BANKNAME'                           
SELECT @QRY=@QRY+CHAR(13)+ ' ,BRANCHNAME'                           
SELECT @QRY=@QRY+CHAR(13)+ ' ,IFSCCODE'                           
SELECT @QRY=@QRY+CHAR(13)+ ' ,ACCOUNTNUMBER'                                            
SELECT @QRY=@QRY+CHAR(13)+ ' ) '          
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                                  
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@PNAME+''' '                                     
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@DOORNO+''' '                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ADDRESS1+''' '                                             
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ADDRESS2+''' '                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@AREA+''' '                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@CITY+''' '                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@STATE+''' '                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PINCODE+''' '                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MOBILE+''' '                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@EMAIL+''' '                                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@TRANID+''' '                                               
SELECT @QRY=@QRY+CHAR(13)+ ' ,''ZZ'' '                                              
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''                                  
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SYSTEMID+''' '                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@DOB+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@DOA+''''                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IDPROOF+''''                           
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IDPROOFNO+''''                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IDPROOFNO2+''''                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@BANKNAME+''''                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@BRANCHNAME+''''                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IFSCCODE+''''                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ACCOUNTNUMBER+''''               
SELECT @QRY=@QRY+CHAR(13)+ ' )'                                                
PRINT @QRY                                                          
 EXEC (@QRY)                                                     
 SELECT @TRANID AS TRANID                                                      
 END TRY                                                      
 BEGIN CATCH                                                      
  DECLARE @ERRORMESSAGE AS VARCHAR(8000)                                                      
  DECLARE @ERRORDATE AS VARCHAR(500)                                                      
  SET @ERRORMESSAGE = ISNULL(ERROR_MESSAGE(),'')                                                      
  PRINT @ERRORMESSAGE                                                      
  SET @ERRORDATE = GETDATE()                                                      
  EXEC [INSERT_ERROR_LOG]                                                     
  @ERRORTRANID = '0'                                                      
  ,@ERRORTIME = @ERRORDATE                                                      
  ,@ERRORQRY = ''                                        
  ,@ERRORMESSAGE = @ERRORMESSAGE                                                      
  RAISERROR(@ERRORMESSAGE,16,1)                                              
 END CATCH                                                      
END         
       
  
  
",


@"
CREATE PROCEDURE [DBO].[PAYDUE_GETLIVESCHEMES]                              
@MOBILENO VARCHAR(15)                              
AS                              
BEGIN                              
 DECLARE @CLOUDTIME VARCHAR(1)                                                  
 DECLARE @DATE SMALLDATETIME                           
SELECT @CLOUDTIME =  CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'CLOUDTIME'                                                   
IF @CLOUDTIME = 'Y'                                                  
SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                                  
ELSE                                                  
SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())                            
 SELECT  S.SCHEMENAME,M.SCHEMEID,M.GROUPCODE,M.REGNO,PNAME,MOBILENO,JOINDATE,S.ISMULTIPLE,S.MULTIPLEAMT,S.INSBY,M.REMARKS,M.LOCKACTIVE ,S.DUEDAYS                            
 ,(SELECT TOP 1 AMOUNT FROM SCHEMETRAN WHERE GROUPCODE=M.GROUPCODE AND REGNO=M.REGNO AND INSTALLMENT = 1)INSAMOUNT                              
 ,(SELECT TOP 1 WEIGHT FROM SCHEMETRAN WHERE GROUPCODE=M.GROUPCODE AND REGNO=M.REGNO AND INSTALLMENT = 1)INSWEIGHT                              
 ,COUNT(INSTALLMENT)PAINDINS                              
 --,MAX(INSTALLMENT)PAINDINS                              
 ,INSTALMENT NOOFINS                              
 ,SUM(T.AMOUNT)AMOUNT                              
 ,SUM(T.WEIGHT)WEIGHT,M.ACTIVE                              
 ,WEIGHTLEDGER,MAXINSPERMONTH                              
 ,(CASE WHEN MAX(INSTALLMENT) >= INSTALMENT THEN MAXINSPERMONTH ELSE                              
 (SELECT COUNT(*) FROM SCHEMETRAN WHERE GROUPCODE=M.GROUPCODE AND REGNO=M.REGNO AND ISNULL(CANCEL,'')='' AND YEAR(RDATE)=YEAR(@DATE) AND MONTH(RDATE)=MONTH(@DATE))                              
 END )PAIDINSMONTH                              
 ,S.SCHEMETYPE,S.METALTYPE,S.FIXEDINS,S.VARIABLEINS VARINS,M.COSTID                 
,(CASE WHEN MAX(INSTALLMENT) >= INSTALMENT THEN MAXINSPERMONTH ELSE                          
 (  SELECT COUNT(*) FROM SCHEMETRAN WHERE GROUPCODE=M.GROUPCODE AND REGNO=M.REGNO AND ISNULL(CANCEL,'')=''             
  AND YEAR(RDATE) = YEAR(CONVERT(SMALLDATETIME, DATEADD(HOUR, 12, DATEADD(MINUTE, 30, GETDATE()))))             
  AND MONTH(RDATE) = MONTH(CONVERT(SMALLDATETIME, DATEADD(HOUR, 12, DATEADD(MINUTE, 30, GETDATE()))))             
  AND DAY(RDATE) = DAY(CONVERT(SMALLDATETIME, DATEADD(HOUR, 12, DATEADD(MINUTE, 30, GETDATE())))))                         
 END )PAIDINSPERDAY                 
 FROM SCHEMEMAST AS M                               
 INNER JOIN SCHEME AS S ON S.SCHEMEID=M.SCHEMEID  
 --INNER JOIN SCHEMEIMAGES AS SI ON SI.SCHEMEID=S.SCHEMEID                              
 INNER JOIN SCHEMETRAN AS T ON T.GROUPCODE=M.GROUPCODE AND T.REGNO=M.REGNO AND ISNULL(CANCEL,'')=''                              
 WHERE UMOBILENO =  @MOBILENO AND ISNULL(M.ACTIVE,'') <> '' AND ISNULL(M.DOCLOSE,'')=''                              
 GROUP BY M.GROUPCODE,M.REGNO,PNAME,MOBILENO,M.SCHEMEID,S.SCHEMENAME,INSTALMENT,WEIGHTLEDGER,MAXINSPERMONTH                              
 ,CANCEL                              
 ,M.ACTIVE,S.SCHEMETYPE,S.METALTYPE,S.FIXEDINS,S.VARIABLEINS,M.COSTID,JOINDATE,S.ISMULTIPLE,S.MULTIPLEAMT,S.INSBY,M.REMARKS,M.LOCKACTIVE,S.DUEDAYS      ORDER BY JOINDATE                      
END 
",


@"

CREATE PROCEDURE [dbo].[REMINDER_SMS]  
AS   
BEGIN  
DECLARE @QRY VARCHAR(8000)    
SELECT @QRY= 'SELECT * FROM (SELECT B.PNAME,A.GROUPCODE,A.REGNO,B.MOBILENO,MAX(A.INSTALLMENT) TABLEINS,YEAR(MAX(RDATE)) CYEAR,MONTH(MAX(RDATE)) CMONTH'  
SELECT @QRY=@QRY+CHAR(13)+ ',MONTH(GETDATE())SMONTH,YEAR(GETDATE())SYEAR,C.INSTALMENT SCHEMEINS FROM SCHEMETRAN  AS A,SCHEMEMAST AS B,SCHEME AS C'  
SELECT @QRY=@QRY+CHAR(13)+ 'WHERE A.GROUPCODE = B.GROUPCODE AND A.REGNO = B.REGNO AND B.SCHEMEID=C.SCHEMEID AND ISNULL(B.DOCLOSE,'''')=''''AND ISNULL(B.UMOBILENO,'''') <>'''''  
SELECT @QRY=@QRY+CHAR(13)+ 'AND ISNULL(A.CANCEL,'''')=''''AND LEN(ISNULL(B.UMOBILENO,''''))=10 GROUP BY B.PNAME,A.GROUPCODE,A.REGNO ,B.MOBILENO,C.INSTALMENT'   
SELECT @QRY=@QRY+CHAR(13)+ ')X WHERE TABLEINS< SCHEMEINS AND (CMONTH <> SMONTH OR CYEAR<>SYEAR)' 
PRINT @QRY  
EXEC (@QRY)  
END

",


@"

CREATE PROCEDURE [DBO].[SP_REORDER_INS]    
@GROUPCODE VARCHAR(10),    
@REGNO VARCHAR(10)    
AS    
BEGIN  
DECLARE @INSNO  INTEGER  
DECLARE @ENTREFNO  VARCHAR(30)   
DECLARE @SNO  VARCHAR(15)   
DECLARE @RECEIPTNO  INTEGER  
DECLARE @SQL NVARCHAR(1000)  
SET @INSNO=0  
DECLARE CUR CURSOR FOR SELECT ROWID,ENTREFNO,RECEIPTNO FROM SCHEMETRAN WHERE GROUPCODE=CONVERT(VARCHAR,@GROUPCODE) AND REGNO=CONVERT(VARCHAR,@REGNO) AND ISNULL(CANCEL,'')='' AND ISNULL(CHEQUERETDATE,'')='' ORDER  BY RDATE ASC,RECEIPTNO    
OPEN CUR  
FETCH NEXT FROM CUR INTO @SNO,@ENTREFNO,@RECEIPTNO   
WHILE @@FETCH_STATUS<>-1    
BEGIN  
SELECT @INSNO=@INSNO+1    
SET @SQL='UPDATE SCHEMETRAN SET INSTALLMENT='+CONVERT(VARCHAR,@INSNO)+' WHERE GROUPCODE='''+CONVERT(VARCHAR,@GROUPCODE)+''' AND REGNO='''+CONVERT(VARCHAR,@REGNO)+''' AND ENTREFNO='''+CONVERT(VARCHAR,@ENTREFNO)+'''  AND RECEIPTNO='''+CONVERT(VARCHAR,
@RECEIPTNO)+''' AND ROWID='''+CONVERT(VARCHAR,@SNO)+''''  
EXECUTE SP_EXECUTESQL  @SQL  
FETCH NEXT FROM CUR INTO @SNO,@ENTREFNO,@RECEIPTNO    
END  
CLOSE CUR  
DEALLOCATE CUR  
END

",
@"
      
CREATE PROC GETSCHEMEPG_SUMMARY     
@COSTID VARCHAR(2) =''    
AS       
BEGIN      
DECLARE @QRY VARCHAR(8000)      
SELECT @QRY= 'SELECT '      
SELECT @QRY=@QRY+CHAR(13)+ 'SUM(CASE WHEN RESULT = ''SUCCESS'' THEN AMOUNT ELSE 0 END) AS TOTALAMOUNT,'      
SELECT @QRY=@QRY+CHAR(13)+ 'COUNT(*) AS TOTALCOUNT,'      
SELECT @QRY=@QRY+CHAR(13)+ 'COUNT(CASE WHEN ISNULL(RESULT, '''') = ''SUCCESS'' THEN 1 END) AS SUCCESSCOUNT,'      
SELECT @QRY=@QRY+CHAR(13)+ 'COUNT(CASE WHEN ISNULL(RESULT, '''') NOT IN (''SUCCESS'', ''PENDING'') THEN 1 END) AS NONSUCCESSCOUNT,'      
SELECT @QRY=@QRY+CHAR(13)+ 'COUNT(CASE WHEN ISNULL(RESULT, '''') = ''PENDING'' THEN 1 END) AS PENDINGCOUNT'      
SELECT @QRY=@QRY+CHAR(13)+ 'FROM SCHEMEPG'      
SELECT @QRY=@QRY+CHAR(13)+ 'WHERE CONVERT(DATE, TRANDATE) = CONVERT(DATE, GETDATE())'      
PRINT @QRY      
EXEC (@QRY)      
END

",
@"

CREATE PROCEDURE [dbo].[SP_REORDER_SAMEINSNOPERMONTH]    
@GROUPCODE VARCHAR(10)  
,@REGNO VARCHAR(10)    
,@SYSID VARCHAR(800)  
,@SAVINGDB VARCHAR(8000)  
,@SAVINGTRANDB VARCHAR(8000)  
AS    
BEGIN  
PRINT ''  
DECLARE @QRY VARCHAR(8000)=''  
SELECT @QRY = 'IF OBJECT_ID('''+@SAVINGDB+'..[TEMPSAMEINSOPERMONTH'+@SYSID+']'',''U'') '  
SELECT @QRY = @QRY +CHAR(13)+ ' IS NOT NULL '  
SELECT @QRY = @QRY +CHAR(13)+ ' DROP TABLE '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTH'+@SYSID+']'  
SELECT @QRY = @QRY +CHAR(13)+ ' IF OBJECT_ID('''+@SAVINGDB+'..[TEMPSAMEINSOPERMONTHFINAL'+@SYSID+']'',''U'') '  
SELECT @QRY = @QRY +CHAR(13)+ ' IS NOT NULL '  
SELECT @QRY = @QRY +CHAR(13)+ ' DROP TABLE '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTHFINAL'+@SYSID+']'  
PRINT @QRY  
EXEC(@QRY)  
SELECT @QRY = 'CREATE TABLE '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTH'+@SYSID+'] '  
SELECT @QRY = @QRY +CHAR(13)+ ' ('  
SELECT @QRY = @QRY +CHAR(13)+ ' OLDINSTALLMENT INT'  
SELECT @QRY = @QRY +CHAR(13)+ ' , RDATEMONTH INT'  
SELECT @QRY = @QRY +CHAR(13)+ ' , RDATEYEAR INT'  
SELECT @QRY = @QRY +CHAR(13)+ ' , NEWINSTALLMENT INT'  
SELECT @QRY = @QRY +CHAR(13)+ ' , ROWID INT IDENTITY(1,1)'  
SELECT @QRY = @QRY +CHAR(13)+ ' , SNO VARCHAR(30)'  
SELECT @QRY = @QRY +CHAR(13)+ ' , ENTREFNO VARCHAR(30)'  
SELECT @QRY = @QRY +CHAR(13)+ ' )'  
PRINT @QRY  
EXEC(@QRY)  
SELECT @QRY = ''  
SELECT @QRY = @QRY +CHAR(13)+ ' INSERT INTO '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTH'+@SYSID+']'  
SELECT @QRY = @QRY +CHAR(13)+ ' ('  
SELECT @QRY = @QRY +CHAR(13)+ ' OLDINSTALLMENT'  
SELECT @QRY = @QRY +CHAR(13)+ ' ,RDATEMONTH,RDATEYEAR,NEWINSTALLMENT,SNO,ENTREFNO)'  
SELECT @QRY = @QRY +CHAR(13)+ ' SELECT INSTALLMENT OLDINSTALLMENT'  
SELECT @QRY = @QRY +CHAR(13)+ ' ,DATEPART(MONTH,RDATE)RDATEMONTH'  
SELECT @QRY = @QRY +CHAR(13)+ ' ,DATEPART(YEAR,RDATE)RDATEYEAR'  
SELECT @QRY = @QRY +CHAR(13)+ ' , ROW_NUMBER() OVER (PARTITION BY DATEPART(MONTH,RDATE),DATEPART(YEAR,RDATE)  ORDER BY RDATE,RECEIPTNO)  NEWINSTALLMENT'  
SELECT @QRY = @QRY +CHAR(13)+ ' ,A.ROWID AS SNO,A.ENTREFNO'  
SELECT @QRY = @QRY +CHAR(13)+ ' FROM '+@SAVINGTRANDB+'..SCHEMETRAN AS A'  
SELECT @QRY = @QRY +CHAR(13)+ ' ,'+@SAVINGDB+'..SCHEMEMAST AS B'  
SELECT @QRY = @QRY +CHAR(13)+ ' ,'+@SAVINGDB+'..SCHEME AS C'  
SELECT @QRY = @QRY +CHAR(13)+ ' WHERE A.GROUPCODE = B.GROUPCODE AND A.REGNO=B.REGNO '  
SELECT @QRY = @QRY +CHAR(13)+ ' AND B.SCHEMEID=C.SCHEMEID'  
SELECT @QRY = @QRY +CHAR(13)+ ' AND ISNULL(C.SAMEINSNOPERMONTH,'''')=''Y'''  
SELECT @QRY = @QRY +CHAR(13)+ ' AND A.GROUPCODE='''+@GROUPCODE+''' '  
SELECT @QRY = @QRY +CHAR(13)+ ' AND A.REGNO = '+@REGNO+''  
SELECT @QRY = @QRY +CHAR(13)+ ' ORDER BY A.RDATE,A.RECEIPTNO'  
PRINT @QRY  
EXEC(@QRY)  
SELECT @QRY = 'SELECT RDATEMONTH,RDATEYEAR,'  
SELECT @QRY = @QRY +CHAR(13)+ ' DENSE_RANK() OVER(ORDER BY RDATEYEAR,RDATEMONTH)NEWINS,SNO'  
SELECT @QRY = @QRY +CHAR(13)+ ' ,ENTREFNO '  
SELECT @QRY = @QRY +CHAR(13)+ ' INTO '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTHFINAL'+@SYSID+']'  
SELECT @QRY = @QRY +CHAR(13)+ ' FROM '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTH'+@SYSID+']'  
PRINT @QRY  
EXEC(@QRY)  
SELECT @QRY = ''  
SELECT @QRY = @QRY +CHAR(13)+ ' UPDATE B SET INSTALLMENT=A.NEWINS '  
SELECT @QRY = @QRY +CHAR(13)+ ' FROM '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTHFINAL'+@SYSID+'] AS A,'  
SELECT @QRY = @QRY +CHAR(13)+ ' '+@SAVINGTRANDB+'..SCHEMETRAN AS B'  
SELECT @QRY = @QRY +CHAR(13)+ ' WHERE A.SNO = B.ROWID '  
SELECT @QRY = @QRY +CHAR(13)+ ' AND A.ENTREFNO=B.ENTREFNO'  
PRINT @QRY  
EXEC(@QRY)  
SELECT @QRY=' SELECT A.GROUPCODE,A.REGNO,A.RDATE,A.INSTALLMENT '  
SELECT @QRY = @QRY +CHAR(13)+ ' FROM '+@SAVINGTRANDB+'..SCHEMETRAN AS A'  
SELECT @QRY = @QRY +CHAR(13)+ ' WHERE A.GROUPCODE='''+@GROUPCODE+''''  
SELECT @QRY = @QRY +CHAR(13)+ ' AND A.REGNO='+@REGNO+''  
SELECT @QRY = @QRY +CHAR(13)+ ' AND ISNULL(A.CANCEL,'''')='''''  
SELECT @QRY = @QRY +CHAR(13)+ ' AND ISNULL(A.CHEQUERETDATE,'''')='''''  
SELECT @QRY = @QRY +CHAR(13)+ ' ORDER BY A.INSTALLMENT'  
PRINT @QRY  
EXEC(@QRY)  
SELECT @QRY = 'IF OBJECT_ID('''+@SAVINGDB+'..[TEMPSAMEINSOPERMONTH'+@SYSID+']'',''U'') '  
SELECT @QRY = @QRY +CHAR(13)+ ' IS NOT NULL '  
SELECT @QRY = @QRY +CHAR(13)+ ' DROP TABLE '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTH'+@SYSID+']'  
SELECT @QRY = @QRY +CHAR(13)+ ' IF OBJECT_ID('''+@SAVINGDB+'..[TEMPSAMEINSOPERMONTHFINAL'+@SYSID+']'',''U'') '  
SELECT @QRY = @QRY +CHAR(13)+ ' IS NOT NULL '  
SELECT @QRY = @QRY +CHAR(13)+ ' DROP TABLE '+@SAVINGDB+'..[TEMPSAMEINSOPERMONTHFINAL'+@SYSID+']'  
PRINT @QRY  
EXEC(@QRY)  
END

",
@"
                          
CREATE PROCEDURE [dbo].[INSERT_ERROR_LOG]  
(  
@ERRORTRANID VARCHAR(20)  
,@ERRORTIME VARCHAR(20)  
,@ERRORQRY AS VARCHAR(100)  
,@ERRORMESSAGE AS VARCHAR(8000)  
)  
AS   
BEGIN  
DECLARE @QRY VARCHAR(8000)  
SELECT @QRY= ' INSERT INTO IN_ERROR_LOG(ERROR_TRANID,ERROR_ON_DATETIME,ERROR_QRY,ERROR_MSG)'  
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES('  
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@ERRORTRANID+''''  
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ERRORTIME+''' '  
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ERRORQRY+''' '  
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+REPLACE(@ERRORMESSAGE,'''','.')+''' '  
SELECT @QRY=@QRY+CHAR(13)+ ' ) '  
PRINT @QRY  
EXEC (@QRY)  
END

",
@"

CREATE  PROCEDURE [dbo].[GETALLRATE]                
AS                 
BEGIN    
DECLARE @QRY VARCHAR(8000)  
SELECT @QRY= 'SELECT  SUM(G18RATE) G18RATE,SUM(G22RATE) G22RATE,SUM(G24RATE) G24RATE, SUM(SRATE) SRATE, SUM(PRATE) PRATE,COSTID FROM('
SELECT @QRY=@QRY+CHAR(13)+ 'SELECT ISNULL(CASE WHEN METALID = ''G'' AND PURITY=''75'' THEN SRATE  END,0) AS G18RATE'        
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''G'' AND PURITY=''91.6'' THEN SRATE  END,0) AS G22RATE'    
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''G'' AND PURITY=''100''  THEN SRATE  END,0) AS G24RATE '   
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''S''  THEN SRATE  END,0) AS SRATE '           
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''P'' AND PURITY=''95'' THEN SRATE  END,0) AS PRATE '           
SELECT @QRY=@QRY+CHAR(13)+ ',COSTID'          
SELECT @QRY=@QRY+CHAR(13)+ 'FROM RATEMAST AS M '           
SELECT @QRY=@QRY+CHAR(13)+ 'WHERE RATEGROUP = (SELECT MAX(RATEGROUP) FROM RATEMAST)'            
SELECT @QRY=@QRY+CHAR(13)+ 'AND METALID IN(''G'',''S'',''P'')'            
SELECT @QRY=@QRY+CHAR(13)+ 'AND PURITY IN (''75'',''91.6'',''95'',''100'') '           
SELECT @QRY=@QRY+CHAR(13)+ ')X'            
SELECT @QRY=@QRY+CHAR(13)+ 'GROUP BY COSTID'      
PRINT @QRY  
EXEC (@QRY)  
END
                       
",
@"

CREATE PROCEDURE [DBO].[INSERTUSERMOBDET]                                      
    @DEVICEID VARCHAR(500),  
    @TOKEN VARCHAR(500),  
 @SYSTEMID VARCHAR(500)  
AS  
BEGIN  
DECLARE @QRY VARCHAR(8000)          
DECLARE @DATE SMALLDATETIME           
DECLARE @CLOUDTIME VARCHAR(1)        
SELECT @CLOUDTIME =  CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'CLOUDTIME'                                 
IF @CLOUDTIME = 'Y'                                
SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                
ELSE                                
SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())            
DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR,@DATE,102)          
DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)    
SELECT @QRY= ' INSERT INTO USERMOBDET'                                
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                
SELECT @QRY=@QRY+CHAR(13)+ ' DEVICEID'                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,TOKEN'    
SELECT @QRY=@QRY+CHAR(13)+ ' ,SYSTEMID'     
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPDATETIME'     
SELECT @QRY=@QRY+CHAR(13)+ ' ) '                                
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                          
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@DEVICEID+''' '                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@TOKEN+''' '      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SYSTEMID+''' '      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+' '+@UPTIME+''''              
SELECT @QRY=@QRY+CHAR(13)+ ' )'                                
PRINT @QRY                                
EXEC (@QRY)   
END

",
@"


      
      
CREATE PROCEDURE [DBO].[POSTAPPROVAL]                                              
@POSTREQ VARCHAR(1),          
@PERSONALID VARCHAR(50),          
@APPROVEDBY INT,        
@REMARKS VARCHAR(500)=''        
        
AS          
BEGIN              
DECLARE @QRY VARCHAR(8000)                  
DECLARE @DATE SMALLDATETIME                   
DECLARE @CLOUDTIME VARCHAR(1)                
SELECT @CLOUDTIME =  CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'CLOUDTIME'                                         
IF @CLOUDTIME = 'Y'                                        
SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                        
ELSE                                        
SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())                    
DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR,@DATE,102)                  
DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)            
SET @QRY = 'UPDATE PERSONALINFO '                                           
SET @QRY = @QRY + CHAR(13) + 'SET APPROVED = ' +              
CASE WHEN @POSTREQ IS NOT NULL THEN '''' + @POSTREQ + '''' ELSE 'NULL' END              
SET @QRY = @QRY + CHAR(13) + ', APPROVED_BY = ' +              
CASE WHEN @APPROVEDBY IS NOT NULL THEN CAST(@APPROVEDBY AS VARCHAR) ELSE 'NULL' END              
SET @QRY = @QRY + CHAR(13) + ', APPROVED_DATE = ''' + @UPDATED + ' ' + @UPTIME + ''''              
SET @QRY = @QRY + CHAR(13) + ', REMARKS = ' +        
CASE WHEN @REMARKS IS NOT NULL THEN '''' + @REMARKS + '''' ELSE 'NULL' END              
SET @QRY = @QRY + CHAR(13) + 'WHERE PERSONALID = ''' + @PERSONALID + ''''                                                                             
PRINT @QRY                                        
EXEC (@QRY)           
DECLARE @COUNT INT          
DECLARE @STATUS VARCHAR(20)          
SELECT @COUNT = COUNT(*) FROM PERSONALINFO WHERE PERSONALID = @PERSONALID AND ISNULL(APPROVED_BY,'')<>''         
SELECT @STATUS = APPROVED FROM PERSONALINFO WHERE PERSONALID = @PERSONALID AND ISNULL(APPROVED_BY,'')<>''        
        
IF @COUNT = 0           
BEGIN           
SELECT 'NOT UPDATED' AS OUTPUT              
END           
ELSE           
BEGIN          
IF @STATUS = 'Y'     BEGIN         SELECT 'APPROVED' AS OUTPUT     END     ELSE     BEGIN         SELECT 'DECLINED' AS OUTPUT     END        
END         
END 




",
@"


CREATE PROCEDURE GETDUEDET        
@COSTID VARCHAR(2)=''    
AS        
BEGIN        
PRINT ''          
DECLARE @QRY VARCHAR(8000)=''          
SELECT @QRY = @QRY +CHAR(13)+ ' SELECT COUNT(*) AS TOTALCNT ,'        
SELECT @QRY = @QRY +CHAR(13)+ ' SUM(X.AMOUNT) AS TOTALAMT'        
SELECT @QRY = @QRY +CHAR(13)+ ' FROM ('        
SELECT @QRY = @QRY +CHAR(13)+ ' SELECT B.PNAME,'         
SELECT @QRY = @QRY +CHAR(13)+ ' A.GROUPCODE, '        
SELECT @QRY = @QRY +CHAR(13)+ ' A.REGNO, '        
SELECT @QRY = @QRY +CHAR(13)+ ' B.MOBILENO,'        
SELECT @QRY = @QRY +CHAR(13)+ ' MAX(A.INSTALLMENT) AS TABLEINS,'        
SELECT @QRY = @QRY +CHAR(13)+ ' YEAR(MAX(RDATE)) AS CYEAR,'        
SELECT @QRY = @QRY +CHAR(13)+ ' MONTH(MAX(RDATE)) AS CMONTH,'        
SELECT @QRY = @QRY +CHAR(13)+ ' MONTH(GETDATE()) AS SMONTH,'        
SELECT @QRY = @QRY +CHAR(13)+ ' YEAR(GETDATE()) AS SYEAR,'        
SELECT @QRY = @QRY +CHAR(13)+ ' A.AMOUNT,'        
SELECT @QRY = @QRY +CHAR(13)+ ' C.INSTALMENT AS SCHEMEINS'        
SELECT @QRY = @QRY +CHAR(13)+ ' FROM SCHEMETRAN AS A'        
SELECT @QRY = @QRY +CHAR(13)+ ' JOIN SCHEMEMAST AS B ON A.GROUPCODE = B.GROUPCODE '        
SELECT @QRY = @QRY +CHAR(13)+ ' AND A.REGNO = B.REGNO'        
SELECT @QRY = @QRY +CHAR(13)+ ' JOIN SCHEME AS C ON B.SCHEMEID = C.SCHEMEID'        
SELECT @QRY = @QRY +CHAR(13)+ ' WHERE ISNULL(B.DOCLOSE, '''') = '''''        
SELECT @QRY = @QRY +CHAR(13)+ ' AND ISNULL(B.UMOBILENO, '''') <> '''''        
SELECT @QRY = @QRY +CHAR(13)+ ' AND ISNULL(A.CANCEL, '''') = '''''        
SELECT @QRY = @QRY +CHAR(13)+ ' GROUP BY B.PNAME, '        
SELECT @QRY = @QRY +CHAR(13)+ ' A.GROUPCODE, '        
SELECT @QRY = @QRY +CHAR(13)+ ' A.REGNO, '        
SELECT @QRY = @QRY +CHAR(13)+ ' B.MOBILENO,'         
SELECT @QRY = @QRY +CHAR(13)+ ' C.INSTALMENT,'         
SELECT @QRY = @QRY +CHAR(13)+ ' A.AMOUNT'        
SELECT @QRY = @QRY +CHAR(13)+ ' ) AS X'        
SELECT @QRY = @QRY +CHAR(13)+ ' WHERE X.TABLEINS < X.SCHEMEINS'        
SELECT @QRY = @QRY +CHAR(13)+ ' AND (X.CMONTH = X.SMONTH OR X.CYEAR = X.SYEAR)'        
 PRINT @QRY          
 EXEC(@QRY)          
 END


",

@"

CREATE PROCEDURE APPCUSTOMERS      
@COSTID VARCHAR (2)=''          
AS          
BEGIN          
PRINT ''            
DECLARE @QRY VARCHAR(8000)=''            
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT '          
SELECT @QRY = @QRY +CHAR(13)+ 'CASE'          
--SELECT @QRY = @QRY +CHAR(13)+ 'WHEN B.UUID IS NULL THEN ''UNDEFINED'''          
SELECT @QRY = @QRY +CHAR(13)+ 'WHEN LEN(B.UUID) > 20 THEN ''IOS'''          
SELECT @QRY = @QRY +CHAR(13)+ 'ELSE ''ANDROID'''          
SELECT @QRY = @QRY +CHAR(13)+ 'END AS DEVICE_TYPE,'          
SELECT @QRY = @QRY +CHAR(13)+ 'COUNT(DISTINCT A.UMOBILENO) AS COUNT'          
SELECT @QRY = @QRY +CHAR(13)+ 'FROM SCHEMEMAST A'          
SELECT @QRY = @QRY +CHAR(13)+ 'INNER JOIN USERDETAIL B ON A.UMOBILENO = B.MOBILENO AND  ISNULL(B.MOBILENO,'''')<>'''''          
SELECT @QRY = @QRY +CHAR(13)+ 'WHERE ISNULL(A.UMOBILENO, '''') <> '''' '          
SELECT @QRY = @QRY +CHAR(13)+ 'AND ISNULL(A.DOCLOSE, '''') = '''''          
SELECT @QRY = @QRY +CHAR(13)+ 'GROUP BY '          
SELECT @QRY = @QRY +CHAR(13)+ 'CASE'          
--SELECT @QRY = @QRY +CHAR(13)+ 'WHEN B.UUID IS NULL THEN ''UNDEFINED'''          
SELECT @QRY = @QRY +CHAR(13)+ 'WHEN LEN(B.UUID) > 20 THEN ''IOS'''          
SELECT @QRY = @QRY +CHAR(13)+ 'ELSE ''ANDROID'''          
SELECT @QRY = @QRY +CHAR(13)+ 'END'          
PRINT @QRY            
EXEC(@QRY)            
END    


",

@"


CREATE PROCEDURE GETSCHEMEPGRECORDS                                
@CHECKPENDING BIT = 0,                                   
@CHECKSUCCESS BIT = 0,                                   
@CHECKFAILURE BIT = 0,             
@FROMDATE DATETIME = NULL,           
@TODATE DATETIME = NULL ,        
@COSTID VARCHAR(2)=''            
AS                
BEGIN                
IF @FROMDATE IS NULL          
SET @FROMDATE = CONVERT(SMALLDATETIME, DATEADD(HOUR, 13, DATEADD(MINUTE, 30, GETDATE())));          
                  
IF @TODATE IS NULL          
SET @TODATE = CONVERT(SMALLDATETIME, DATEADD(HOUR, 13, DATEADD(MINUTE, 30, GETDATE())));          
          
SELECT A.ROWID, TRANID, TRANDATE, ACTUALTIME, B.GROUPCODE, B.REGNO, B.PNAME ,A.UMOBILENO ,        
RESULT, INSTALLMENT, AMOUNT, RATE, WEIGHT, RECEIPTNO, PAYMENTID,          
SYSTEMID, MODEOFPAY, D.METALTYPE, GENERATE,C.PNAME,B.SCHEMEID,D.SCHEMENAME          
FROM SCHEMEPG A         
LEFT JOIN SCHEMEMAST B ON A.GROUPCODE=B.GROUPCODE  AND A.REGNO=B.REGNO        
LEFT JOIN PERSONALINFO C ON B.ROWID=C.PERSONALID       
LEFT JOIN SCHEME D ON B.SCHEMEID=D.SCHEMEID        
WHERE           
TRANDATE >=@FROMDATE AND TRANDATE <= @TODATE      
AND           
(          
(@CHECKFAILURE = 1 AND RESULT NOT IN ('SUCCESS', 'PENDING'))          
OR (@CHECKSUCCESS = 1 AND RESULT = 'SUCCESS')          
OR (@CHECKPENDING = 1 AND RESULT = 'PENDING')        
)    
ORDER BY     
A.ROWID   
END  



",

@"


  
  
CREATE PROCEDURE ACCOUNTCREATE        
AS        
BEGIN        
PRINT ''          
DECLARE @QRY VARCHAR(8000)=''          
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT '        
SELECT @QRY = @QRY +CHAR(13)+ 'COUNT(CASE WHEN A.UPDATED = CAST(GETDATE() AS DATE) THEN 1 END) AS TODAY_COUNT,'        
SELECT @QRY = @QRY +CHAR(13)+ 'COUNT(CASE WHEN A.UPDATED >= DATEADD(WEEK, DATEDIFF(WEEK, 0, GETDATE()), 0) THEN 1 END) AS THIS_WEEK_COUNT,'        
SELECT @QRY = @QRY +CHAR(13)+ 'COUNT(CASE WHEN A.UPDATED >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0) THEN 1 END) AS THIS_MONTH_COUNT'        
SELECT @QRY = @QRY +CHAR(13)+ 'FROM USERDETAIL A'        
PRINT @QRY          
EXEC(@QRY)          
END 



",

@"


    
CREATE PROCEDURE GETHOURSTRANS          
 @FROMDATE VARCHAR(10)          
,@TODATE VARCHAR(10)       
,@COSTID VARCHAR(2)=''        
AS          
BEGIN          
PRINT ''            
DECLARE @QRY VARCHAR(8000)=''            
SELECT @QRY = @QRY +CHAR(13)+ 'WITH HOURRANGES AS ( '          
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT ''0-4'' AS HOUR_GROUP, 0 AS STARTHOUR, 4 AS ENDHOUR'          
SELECT @QRY = @QRY +CHAR(13)+ 'UNION ALL'        
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT ''4-8'', 4, 8'        
SELECT @QRY = @QRY +CHAR(13)+ 'UNION ALL'       
SELECT @QRY = @QRY +CHAR(13)+ ' SELECT ''8-12'', 8, 12'        
SELECT @QRY = @QRY +CHAR(13)+ 'UNION ALL'  --WHEN DATEPART(HOUR, ACTUALTIME) >= 12 AND DATEPART(HOUR, ACTUALTIME) < 16 THEN '12-16'      
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT ''12-16'', 12, 16'        
SELECT @QRY = @QRY +CHAR(13)+ 'UNION ALL'       
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT ''16-20'', 16, 20'        
SELECT @QRY = @QRY +CHAR(13)+ 'UNION ALL'       
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT ''20-24'', 20, 24)'        
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT'        
SELECT @QRY = @QRY +CHAR(13)+ 'HR.HOUR_GROUP,COUNT(SP.ACTUALTIME) AS SUCCESS_COUNT'        
SELECT @QRY = @QRY +CHAR(13)+ 'FROM HOURRANGES HR LEFT JOIN SCHEMEPG SP  '        
SELECT @QRY = @QRY +CHAR(13)+ 'ON DATEPART(HOUR, SP.ACTUALTIME) >= HR.STARTHOUR'        
SELECT @QRY = @QRY +CHAR(13)+ 'AND DATEPART(HOUR, SP.ACTUALTIME) < HR.ENDHOUR'        
SELECT @QRY = @QRY +CHAR(13)+ 'AND SP.RESULT = ''SUCCESS'' '       
SELECT @QRY = @QRY +CHAR(13)+ 'AND SP.TRANDATE BETWEEN '''+@FROMDATE+''' AND '''+@TODATE+''''          
SELECT @QRY = @QRY +CHAR(13)+ 'GROUP BY HR.HOUR_GROUP'        
SELECT @QRY = @QRY +CHAR(13)+ 'ORDER BY HR.HOUR_GROUP'        
PRINT @QRY          
EXEC(@QRY)          
END



",

@"

CREATE PROCEDURE GETPAYMENTCOUNTS        
 @FROMDATE VARCHAR(10)        
,@TODATE VARCHAR(10)        
,@COSTID VARCHAR(2)=''      
AS        
BEGIN        
PRINT ''          
DECLARE @QRY VARCHAR(8000)=''         
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT COUNT(CASE WHEN RESULT = ''SUCCESS'' THEN 1 END) AS SUCCESSCNT,'      
SELECT @QRY = @QRY +CHAR(13)+ 'SUM(CASE WHEN RESULT = ''SUCCESS'' THEN AMOUNT END) AS TOTALAMT,'      
SELECT @QRY = @QRY +CHAR(13)+ 'COUNT(CASE WHEN RESULT NOT IN(''SUCCESS'', ''PENDING'') THEN 1 END) AS FAILURECNT,'      
SELECT @QRY = @QRY +CHAR(13)+ 'COUNT(CASE WHEN RESULT = ''PENDING'' THEN 1 END) AS PENDINGCNT'      
SELECT @QRY = @QRY +CHAR(13)+ 'FROM SCHEMEPG WHERE TRANDATE BETWEEN '''+@FROMDATE+''' AND '''+@TODATE+''''      
PRINT @QRY        
EXEC(@QRY)        
END

",
@"


CREATE PROCEDURE GETVERSIONCOUNT        
 @FROMDATE VARCHAR(10)        
,@TODATE VARCHAR(10)       
,@COSTID VARCHAR(2)=''    
AS        
BEGIN        
PRINT ''          
DECLARE @QRY VARCHAR(8000)=''         
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT SYSTEMID, COUNT(*) AS CNT '      
SELECT @QRY = @QRY +CHAR(13)+ 'FROM SCHEMEPG WHERE RESULT=''SUCCESS'' AND TRANDATE BETWEEN '''+@FROMDATE+''' AND '''+@TODATE+''' GROUP BY SYSTEMID'      
PRINT @QRY        
EXEC(@QRY)        
END 
 



",
@"

CREATE PROCEDURE [DBO].[GET_GOLDRATE]                  
AS                   
BEGIN          
DECLARE @QRY VARCHAR(8000)          
SELECT @QRY= 'SELECT SUM(GRATE) GRATE, SUM(SRATE) SRATE, SUM(PRATE) PRATE,UPTIME,COSTID FROM('                
SELECT @QRY=@QRY+CHAR(13)+ 'SELECT ISNULL(CASE WHEN METALID = ''G''  THEN SRATE  END,0) AS GRATE'                
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''S''  THEN SRATE  END,0) AS SRATE'               
SELECT @QRY=@QRY+CHAR(13)+ ',ISNULL(CASE WHEN METALID = ''P''  THEN SRATE  END,0) AS PRATE'         
SELECT @QRY=@QRY+CHAR(13)+ ',FORMAT(CAST(UPTIME AS DATETIME),''dd-MM-yyyy HH:mm'') AS UPTIME'                
SELECT @QRY=@QRY+CHAR(13)+ ',COSTID'              
SELECT @QRY=@QRY+CHAR(13)+ 'FROM RATEMAST AS M'                
SELECT @QRY=@QRY+CHAR(13)+ 'WHERE RATEGROUP = (SELECT MAX(RATEGROUP) FROM RATEMAST)'                
SELECT @QRY=@QRY+CHAR(13)+ 'AND METALID IN(''G'',''S'',''P'')'                
SELECT @QRY=@QRY+CHAR(13)+ 'AND PURITY = ''91.6'''                
SELECT @QRY=@QRY+CHAR(13)+ ')X'                
SELECT @QRY=@QRY+CHAR(13)+ 'GROUP BY UPTIME,COSTID'              
PRINT @QRY          
EXEC (@QRY)          
END  
 
",
@"

CREATE PROCEDURE GETDUEDET_RECORDS        
@COSTID VARCHAR(2)=''    
AS        
BEGIN        
PRINT ''          
DECLARE @QRY VARCHAR(8000)=''          
SELECT @QRY = @QRY +CHAR(13)+ ' SELECT X.GROUPCODE,X.REGNO,X.MOBILENO,X.PNAME,X.AMOUNT'              
SELECT @QRY = @QRY +CHAR(13)+ ' FROM ('        
SELECT @QRY = @QRY +CHAR(13)+ ' SELECT B.PNAME,'         
SELECT @QRY = @QRY +CHAR(13)+ ' A.GROUPCODE, '        
SELECT @QRY = @QRY +CHAR(13)+ ' A.REGNO, '        
SELECT @QRY = @QRY +CHAR(13)+ ' B.MOBILENO,'        
SELECT @QRY = @QRY +CHAR(13)+ ' MAX(A.INSTALLMENT) AS TABLEINS,'        
SELECT @QRY = @QRY +CHAR(13)+ ' YEAR(MAX(RDATE)) AS CYEAR,'        
SELECT @QRY = @QRY +CHAR(13)+ ' MONTH(MAX(RDATE)) AS CMONTH,'        
SELECT @QRY = @QRY +CHAR(13)+ ' MONTH(GETDATE()) AS SMONTH,'        
SELECT @QRY = @QRY +CHAR(13)+ ' YEAR(GETDATE()) AS SYEAR,'        
SELECT @QRY = @QRY +CHAR(13)+ ' A.AMOUNT,'        
SELECT @QRY = @QRY +CHAR(13)+ ' C.INSTALMENT AS SCHEMEINS'        
SELECT @QRY = @QRY +CHAR(13)+ ' FROM SCHEMETRAN AS A'        
SELECT @QRY = @QRY +CHAR(13)+ ' JOIN SCHEMEMAST AS B ON A.GROUPCODE = B.GROUPCODE '        
SELECT @QRY = @QRY +CHAR(13)+ ' AND A.REGNO = B.REGNO'        
SELECT @QRY = @QRY +CHAR(13)+ ' JOIN SCHEME AS C ON B.SCHEMEID = C.SCHEMEID'        
SELECT @QRY = @QRY +CHAR(13)+ ' WHERE ISNULL(B.DOCLOSE, '''') = '''''        
SELECT @QRY = @QRY +CHAR(13)+ ' AND ISNULL(B.UMOBILENO, '''') <> '''''        
SELECT @QRY = @QRY +CHAR(13)+ ' AND ISNULL(A.CANCEL, '''') = '''''        
SELECT @QRY = @QRY +CHAR(13)+ ' GROUP BY B.PNAME, '        
SELECT @QRY = @QRY +CHAR(13)+ ' A.GROUPCODE, '        
SELECT @QRY = @QRY +CHAR(13)+ ' A.REGNO, '        
SELECT @QRY = @QRY +CHAR(13)+ ' B.MOBILENO,'         
SELECT @QRY = @QRY +CHAR(13)+ ' C.INSTALMENT,'         
SELECT @QRY = @QRY +CHAR(13)+ ' A.AMOUNT'        
SELECT @QRY = @QRY +CHAR(13)+ ' ) AS X'        
SELECT @QRY = @QRY +CHAR(13)+ ' WHERE X.TABLEINS < X.SCHEMEINS'        
SELECT @QRY = @QRY +CHAR(13)+ ' AND (X.CMONTH = X.SMONTH OR X.CYEAR = X.SYEAR)'               
 PRINT @QRY          
 EXEC(@QRY)          
 END

 
",
@"

CREATE PROCEDURE GET_NOSCHEME_CUSTOMERS  
AS  
BEGIN  
DECLARE @QRY VARCHAR(8000)=''  
PRINT ''          
SELECT @QRY=@QRY+CHAR(13)+'SELECT UMOBILENO,EMAILID,PNAME,UPDATED'  
SELECT @QRY=@QRY+CHAR(13)+'FROM USERDETAIL WHERE UMOBILENO'  
SELECT @QRY=@QRY+CHAR(13)+'NOT IN (SELECT UMOBILENO FROM SCHEMEMAST WHERE ISNULL(UMOBILENO,'''')<>'''')'  
EXEC(@QRY)   
END

",
@"

CREATE PROCEDURE [dbo].[GETTRANSFERSYNCCOUNT]          
AS          
BEGIN          
PRINT ''            
DECLARE @QRY VARCHAR(8000)=''            
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT ''JOINSCHEME'' AS RESULT, COUNT(*) AS COUNT'          
SELECT @QRY = @QRY +CHAR(13)+ 'FROM SCHEMETRAN T'          
SELECT @QRY = @QRY +CHAR(13)+ 'INNER JOIN SCHEMEPG S ON S.PAYMENTID = T.BOOKNO AND S.RECEIPTNO = T.RECEIPTNO AND T.INSTALLMENT = 1'          
SELECT @QRY = @QRY +CHAR(13)+ 'WHERE ISNULL(T.TRANSFERED, '''') <> ''Y'''          
SELECT @QRY = @QRY +CHAR(13)+ 'UNION ALL'          
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT ''MONTHENTRY'' AS RESULT, COUNT(*) AS COUNT'          
SELECT @QRY = @QRY +CHAR(13)+ 'FROM SCHEMETRAN T'          
SELECT @QRY = @QRY +CHAR(13)+ 'INNER JOIN SCHEMEPG S ON S.PAYMENTID = T.BOOKNO AND S.RECEIPTNO = T.RECEIPTNO AND T.INSTALLMENT <> 1'          
SELECT @QRY = @QRY +CHAR(13)+ 'WHERE ISNULL(T.TRANSFERED, '''') <> ''Y'''          
SELECT @QRY = @QRY +CHAR(13)+ 'UNION ALL'          
SELECT @QRY = @QRY +CHAR(13)+ 'SELECT ''ADDEXISITING'' AS RESULT, COUNT(*) AS COUNT'          
SELECT @QRY = @QRY +CHAR(13)+ 'FROM SCHEMEMAST'          
SELECT @QRY = @QRY +CHAR(13)+ 'WHERE ISNULL(UMOBILENO, '''') <> '''' AND ISNULL(ACTIVE, '''') = ''N'''          
PRINT @QRY            
EXEC(@QRY)            
END 


",
@"

CREATE PROCEDURE GET_APPCUSTOMERS_REPORT         
@DEVICETYPE VARCHAR(10) = ''        
AS            
BEGIN            
DECLARE @QRY VARCHAR(MAX) = ''        
SELECT @QRY = @QRY + CHAR(13) + 'SELECT DISTINCT B.PNAME, B.UMOBILENO, B.EMAILID,'        
SELECT @QRY = @QRY + CHAR(13) + 'COUNT(DISTINCT A.UMOBILENO) AS CNT FROM SCHEMEMAST A'        
SELECT @QRY = @QRY + CHAR(13) + 'INNER JOIN USERDETAIL B ON A.UMOBILENO = B.MOBILENO AND  ISNULL(B.MOBILENO,'''')<>'''''        
SELECT @QRY = @QRY + CHAR(13) + 'WHERE ISNULL(A.UMOBILENO, '''') <> '''' AND ISNULL(A.DOCLOSE, '''') = '''''        
SELECT @QRY = @QRY + CHAR(13) + 'AND ('         
IF @DEVICETYPE = 'IOS'        
SELECT @QRY = @QRY + CHAR(13) + 'LEN(ISNULL(B.UUID, '''')) > 20'        
ELSE       
SELECT @QRY = @QRY + CHAR(13) + 'LEN(ISNULL(B.UUID, '''')) <= 20'         
SELECT @QRY = @QRY + CHAR(13) + ')'        
SELECT @QRY = @QRY + CHAR(13) + 'GROUP BY B.PNAME, B.UMOBILENO, B.EMAILID'        
PRINT @QRY        
EXEC(@QRY)        
END

",
@"

CREATE PROCEDURE GETCLOSEDSCHEMESDET      
    @FROMDATE SMALLDATETIME,      
    @TODATE SMALLDATETIME      
AS      
BEGIN      
SELECT A.PNAME,A.MOBILENO,A.GROUPCODE,A.REGNO,B.SCHEMENAME,A.DOCLOSE        
FROM SCHEMEMAST A       
LEFT JOIN SCHEME B ON A.SCHEMEID=B.SCHEMEID       
WHERE ISNULL(A.DOCLOSE,'')<>''  AND A.DOCLOSE BETWEEN @FROMDATE  AND @TODATE  
ORDER BY A.JOINDATE DESC      
END

",
@"

CREATE PROCEDURE GETCUSTDATAFRGRID    
@GROUPCODE VARCHAR(10),  
@REGNO INT        
AS    
BEGIN    
DECLARE @QRY VARCHAR(8000) = ''    
SELECT @QRY = @QRY + CHAR(13) + 'SELECT '    
SELECT @QRY = @QRY + CHAR(13) + 'S.SCHEMEID, S.SCHEMENAME, SM.GROUPCODE, SM.REGNO, SM.PNAME, SM.UMOBILENO,'    
SELECT @QRY = @QRY + CHAR(13) + 'SM.MOBILENO, SM.JOINDATE, SM.DOCLOSE, S.INSTALMENT, S.WEIGHTLEDGER,'    
SELECT @QRY = @QRY + CHAR(13) + 'SC.MAXINS, SC.RDATE AS LAST_TRANS_DATE, SC.TOTAMOUNT,'    
SELECT @QRY = @QRY + CHAR(13) + 'SC.TOTWEIGHT, ST.WEIGHT, ST.AMOUNT'    
SELECT @QRY = @QRY + CHAR(13) + 'FROM '    
SELECT @QRY = @QRY + CHAR(13) + 'SCHEME S '    
SELECT @QRY = @QRY + CHAR(13) + 'INNER JOIN SCHEMEMAST SM ON S.SCHEMEID = SM.SCHEMEID '    
SELECT @QRY = @QRY + CHAR(13) + 'INNER JOIN SCHEMETRAN ST ON ST.GROUPCODE = SM.GROUPCODE AND ST.REGNO = SM.REGNO '    
SELECT @QRY = @QRY + CHAR(13) + 'INNER JOIN (SELECT GROUPCODE, REGNO, MAX(INSTALLMENT) AS MAXINS,'    
SELECT @QRY = @QRY + CHAR(13) + 'MAX(RDATE) AS RDATE, CONVERT(DECIMAL(10,3), SUM(WEIGHT)) AS TOTWEIGHT,'    
SELECT @QRY = @QRY + CHAR(13) + 'SUM(AMOUNT) AS TOTAMOUNT FROM SCHEMETRAN WHERE '    
SELECT @QRY = @QRY + CHAR(13) + 'ISNULL(CANCEL, '''') = '''' AND ISNULL(CHEQUERETDATE, '''') = '''' '    
SELECT @QRY = @QRY + CHAR(13) + 'GROUP BY GROUPCODE, REGNO) SC ON SC.GROUPCODE = SM.GROUPCODE AND SC.REGNO = SM.REGNO '    
SELECT @QRY = @QRY + CHAR(13) + 'WHERE SM.GROUPCODE =''' +@GROUPCODE+''' AND SM.REGNO ='+LTRIM(@REGNO)+' AND ST.INSTALLMENT = SC.MAXINS'    
PRINT @QRY    
EXEC(@QRY)    
END  


",
@"


CREATE PROCEDURE [dbo].[GET_RECEIPT_DET]                  
@GROUPCODE VARCHAR(10)                  
,@REGNO VARCHAR(10)               
,@INS varchar(10)              
AS                  
BEGIN                  
SELECT TOP 1 (SELECT (ST.GROUPCODE+ '-' + CAST(ST.REGNO AS varchar))) AS ACCOUNT,              
CONVERT(VARCHAR,RDATE,3) AS RDATE,              
A.TRANID,              
A.PAYMENTID              
,(CASE WHEN ISNULL(ST.ACCODE,'')='ONLINE' THEN 'ONLINE' WHEN ISNULL(ST.ACCODE,'')='APP' THEN 'APP' WHEN ISNULL(ST.ACCODE,'')='WEB'             
THEN 'ONLINE'  WHEN ISNULL(ST.ACCODE,'')='' AND MODEPAY='R'THEN             
'ONLINE' WHEN ISNULL(ST.ACCODE,'')='NETPAY' then 'ONLINE' ELSE 'DIRECT' END)MODEPAY                  
,ST.RECEIPTNO              
,ST.INSTALLMENT                 
,ST.AMOUNT        
,ST.WEIGHT  
,A.UMOBILENO  
FROM SCHEMETRAN ST              
INNER JOIN              
SCHEMEPG A ON              
A.PAYMENTID = ST.BOOKNO                
WHERE ST.GROUPCODE = @GROUPCODE AND ST.REGNO = @REGNO AND ST.INSTALLMENT=@INS ORDER BY ST.INSTALLMENT                 
            
END 


",
@"


CREATE PROCEDURE GETPAYMENTDETAILS    
@MOBILENO VARCHAR(20),  
@GROUPCODE VARCHAR(10),  
@REGNO INT        
AS    
BEGIN    
DECLARE @QRY VARCHAR(8000) = ''    
SELECT @QRY = @QRY + CHAR(13) + 'SELECT T.RECEIPTNO,T.INSTALLMENT AS INS, T.RATE,'  
SELECT @QRY = @QRY + CHAR(13) + 'T.UPDATETIME AS [DATE],T.AMOUNT,T.WEIGHT,('  
SELECT @QRY = @QRY + CHAR(13) + 'SELECT SUM(AMOUNT)FROM SCHEMETRAN WHERE GROUPCODE = T.GROUPCODE'  
SELECT @QRY = @QRY + CHAR(13) + 'AND REGNO = T.REGNO AND INSTALLMENT <= T.INSTALLMENT) AS TOTAMOUNT,'  
SELECT @QRY = @QRY + CHAR(13) + '(SELECT SUM(WEIGHT) FROM SCHEMETRAN WHERE GROUPCODE = T.GROUPCODE AND REGNO = T.REGNO'  
SELECT @QRY = @QRY + CHAR(13) + 'AND INSTALLMENT <= T.INSTALLMENT) AS TOTWEIGHT,'  
SELECT @QRY = @QRY + CHAR(13) + 'CASE'  
SELECT @QRY = @QRY + CHAR(13) + 'WHEN ISNULL(T.ACCODE, '''') IN (''ONLINE'', ''NETPAY'', ''WEB'') THEN ''ONLINE'''  
SELECT @QRY = @QRY + CHAR(13) + 'WHEN ISNULL(T.ACCODE, '''') = '''' AND T.MODEPAY = ''R'' THEN ''ONLINE'''  
SELECT @QRY = @QRY + CHAR(13) + 'WHEN ISNULL(T.ACCODE, '''') = ''APP'' THEN ''APP'''  
SELECT @QRY = @QRY + CHAR(13) + 'ELSE ''DIRECT'''  
SELECT @QRY = @QRY + CHAR(13) + 'END AS MODE FROM SCHEMETRAN AS T INNER JOIN '  
SELECT @QRY = @QRY + CHAR(13) + 'SCHEMEMAST AS M ON T.GROUPCODE = M.GROUPCODE AND T.REGNO = M.REGNO'  
SELECT @QRY = @QRY + CHAR(13) + 'INNER JOIN SCHEME AS S ON S.SCHEMEID = M.SCHEMEID'  
SELECT @QRY = @QRY + CHAR(13) + 'WHERE M.UMOBILENO = ''' +@MOBILENO+''' AND ISNULL(T.CANCEL, '''') = '''' AND M.GROUPCODE = ''' +@GROUPCODE+''''  
SELECT @QRY = @QRY + CHAR(13) + 'AND M.REGNO ='+LTRIM(@REGNO)+' ORDER BY T.INSTALLMENT ASC'  
PRINT @QRY    
EXEC(@QRY)    
END  




",
@"

      
CREATE PROCEDURE [dbo].[SP_INSERTNOTIFICATIONDATA]                                        
(                                        
 @MOBILENO VARCHAR(20)            
,@TOKEN VARCHAR(8000)            
,@TITLE VARCHAR(80)            
,@CAMPAIGN VARCHAR(8000)      
,@MESSAGE VARCHAR(8000)            
,@IMAGEURL VARCHAR(8000)            
,@STATUS VARCHAR(8000)            
,@USERID VARCHAR(10)           
,@RESPONSE VARCHAR(8000)            
,@READ VARCHAR(10)     
,@IMAGES VARCHAR(8000)      
)                                
AS                                         
BEGIN                                        
 BEGIN                                       
 PRINT '1'               
 DECLARE @DATE SMALLDATETIME                                                                
 DECLARE @CLOUDTIME VARCHAR(1)                                        
 SELECT @CLOUDTIME =  ctlText FROM SOFTCONTROL WHERE ctlId = 'CLOUDTIME'                                         
 PRINT '2'                                        
 IF @CLOUDTIME = 'Y'                                        
  SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                        
 ELSE                                        
  SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())                                        
 PRINT '3'                                        
 DECLARE @QRY VARCHAR(8000)                                        
 DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR,@DATE,102)                                        
 DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)                                                                                    
 PRINT 'NOTIFICATION INSERT'                                        
 SELECT @QRY= ' INSERT INTO NOTIFICATIONDATA'                                     
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                      
SELECT @QRY=@QRY+CHAR(13)+ '  '''+@MOBILENO+''''                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@TOKEN+''''                                   
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@TITLE+''' '                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@CAMPAIGN+''''                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MESSAGE+''''                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IMAGEURL+''''     
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@STATUS+''''                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@USERID+''''     
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''     
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPTIME+''''     
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@RESPONSE+''''                                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@READ+''''     
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IMAGES+''''     
SELECT @QRY=@QRY+CHAR(13)+ ' )'                              
PRINT @QRY                                        
EXEC (@QRY)                                                             
 END                                      
END     

",
@"


  
CREATE PROCEDURE [dbo].[SP_INSERTFEEDBACK]                                    
(                                    
@MOBILENO VARCHAR(20)        
,@SUB VARCHAR(8000)        
,@MESSAGE VARCHAR(8000)        
,@SYSTEMID VARCHAR(10)        
)                                    
AS                                     
BEGIN                                    
BEGIN                                   
PRINT '1'           
DECLARE @DATE SMALLDATETIME                                                            
DECLARE @CLOUDTIME VARCHAR(1)                                    
SELECT @CLOUDTIME =  ctlText FROM SOFTCONTROL WHERE ctlId = 'CLOUDTIME'                                     
PRINT '2'                                    
IF @CLOUDTIME = 'Y'                                    
SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                    
ELSE                                    
SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())                                    
PRINT '3'                                    
DECLARE @QRY VARCHAR(8000)                                    
DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR,@DATE,102)                                    
DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)                                                                                
PRINT 'FEEDBACK INSERT'                                    
SELECT @QRY= ' INSERT INTO FEEDBACK'                                 
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                  
SELECT @QRY=@QRY+CHAR(13)+ '  '''+@MOBILENO+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SUB+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MESSAGE+''' '                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPTIME+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SYSTEMID+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' )'                          
PRINT @QRY                                    
EXEC (@QRY)                         
                                  
END                                  
END 


",
@"

            
CREATE PROCEDURE [dbo].[INSERTPERSONALINFOAPPROVAL]                                    
(                                                         
@COSTID VARCHAR(2)                                                                                 
,@TITLE VARCHAR(10)                                    
,@INITIAL VARCHAR(10)                                    
,@PNAME VARCHAR(50)                                                            
,@DOORNO VARCHAR(50)                                    
,@ADDRESS1 VARCHAR(50)                                    
,@ADDRESS2 VARCHAR(50)                                    
,@AREA VARCHAR(30)                                    
,@CITY VARCHAR(30)                                    
,@STATE VARCHAR(30)                                    
,@COUNTRY VARCHAR(30)                                    
,@PINCODE VARCHAR(7)                                                         
,@MOBILE VARCHAR(30)                                    
,@EMAIL VARCHAR(75)                                                                            
,@DOB VARCHAR(15)                                                                              
,@APPVER VARCHAR(50)             
,@IDPROOF VARCHAR(100)            
,@IDPROOFNO VARCHAR(100)  
,@IDPROOFNO2 VARCHAR(100)  
,@INSAMOUNT VARCHAR(50)                                    
,@SCHEMEID VARCHAR(10)            
,@INSWEIGHT VARCHAR(10)            
,@BANKNAME VARCHAR(50) =''          
,@BRANCHNAME VARCHAR(50) =''           
,@IFSCCODE VARCHAR(20)  =''          
,@ACCOUNTNUMBER VARCHAR(60) =''            
)                                    
AS                                     
BEGIN            
DECLARE @QRY VARCHAR(8000)              
DECLARE @ROWID VARCHAR(30)            
DECLARE @DATE SMALLDATETIME               
DECLARE @CLOUDTIME VARCHAR(1)            
SELECT @CLOUDTIME =  CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'CLOUDTIME'                                     
IF @CLOUDTIME = 'Y'                                    
SELECT @DATE = CONVERT(SMALLDATETIME,DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())))                                    
ELSE                                    
SELECT @DATE = CONVERT(SMALLDATETIME,GETDATE())                
DECLARE @UPDATED VARCHAR(12) = CONVERT(VARCHAR,@DATE,102)              
DECLARE @UPTIME VARCHAR(12) = CONVERT(VARCHAR,@DATE,108)               
BEGIN             
DECLARE @SNO VARCHAR(10)                                    
DECLARE @TABLENAME VARCHAR(50)                                    
SET @TABLENAME = 'SCHEMETRAN'                                    
IF (SELECT TOP 1 COUNT(1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE) ) = 0                                    
BEGIN                                     
SET @SNO = 1                                    
INSERT INTO SNOCREATOR (TABLENAME,[VALUE],UPDATED) VALUES(@TABLENAME,@SNO,@UPDATED)                                    
END                                     
ELSE                                    
BEGIN                                    
SELECT @SNO = CONVERT(VARCHAR,CONVERT(INT,[VALUE])+1) FROM SNOCREATOR WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE)                                    
UPDATE SNOCREATOR SET [VALUE] = @SNO WHERE TABLENAME = @TABLENAME AND  YEAR(UPDATED) = YEAR(@DATE) AND  MONTH(UPDATED) = MONTH(@DATE)                                     
END                                    
SET @ROWID = RIGHT('00'+CONVERT(VARCHAR,YEAR(@DATE)),2) +                                    
(RIGHT('00'+CONVERT(VARCHAR,MONTH(@DATE)),2) ) +                                    
RIGHT('00000'+@SNO,4)                                    
END              
SELECT @QRY= ' INSERT INTO PERSONALINFO'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                    
SELECT @QRY=@QRY+CHAR(13)+ ' COSTID'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,PERSONALID'                            
SELECT @QRY=@QRY+CHAR(13)+ ' ,TITLE'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,INITIAL'                           
SELECT @QRY=@QRY+CHAR(13)+ ' ,PNAME'                                                            
SELECT @QRY=@QRY+CHAR(13)+ ' ,DOORNO'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,ADDRESS1'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,ADDRESS2'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,AREA'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,CITY'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,STATE'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,COUNTRY'                        
SELECT @QRY=@QRY+CHAR(13)+ ' ,PINCODE'                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,MOBILE'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,EMAIL'                                                      
SELECT @QRY=@QRY+CHAR(13)+ ' ,UPDATETIME'                                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,DOB'                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,APPVER'            
SELECT @QRY=@QRY+CHAR(13)+ ' ,IDPROOF'            
SELECT @QRY=@QRY+CHAR(13)+ ' ,IDPROOFNO'   
SELECT @QRY=@QRY+CHAR(13)+ ' ,IDPROOFNO2'  
SELECT @QRY=@QRY+CHAR(13)+ ' ,BANKNAME'             
SELECT @QRY=@QRY+CHAR(13)+ ' ,BRANCHNAME'             
SELECT @QRY=@QRY+CHAR(13)+ ' ,IFSCCODE'             
SELECT @QRY=@QRY+CHAR(13)+ ' ,ACCOUNTNUMBER'             
SELECT @QRY=@QRY+CHAR(13)+ ' ,INSAMOUNT'             
SELECT @QRY=@QRY+CHAR(13)+ ' ,SCHEMEID'             
SELECT @QRY=@QRY+CHAR(13)+ ' ,APPROVED'            
SELECT @QRY=@QRY+CHAR(13)+ ' ,TRANSFERED'           
SELECT @QRY=@QRY+CHAR(13)+ ' ,INSWEIGHT'          
SELECT @QRY=@QRY+CHAR(13)+ ' ) '                                    
SELECT @QRY=@QRY+CHAR(13)+ ' VALUES '                              
SELECT @QRY=@QRY+CHAR(13)+ ' ('                                    
SELECT @QRY=@QRY+CHAR(13)+ ' '''+@COSTID+''' '                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ROWID+''' '                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@TITLE+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@INITIAL+''' '                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PNAME+''''                                                         
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@DOORNO+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ADDRESS1+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ADDRESS2+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@AREA+''''                                
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@CITY+''''                         
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@STATE+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@COUNTRY+''''                                 
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@PINCODE+''''                                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@MOBILE+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@EMAIL+''''                                                          
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@UPDATED+' '+@UPTIME+''''                                                         
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@DOB+''''                                    
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@APPVER+''''             
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IDPROOF+''''             
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IDPROOFNO+''''  
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IDPROOFNO2+''''      
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@BANKNAME+''''            
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@BRANCHNAME+''''            
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@IFSCCODE+''''            
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@ACCOUNTNUMBER+''''            
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@INSAMOUNT+''''            
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@SCHEMEID+''''            
SELECT @QRY=@QRY+CHAR(13)+ ' ,''P'''            
SELECT @QRY=@QRY+CHAR(13)+ ' ,''Y'''            
SELECT @QRY=@QRY+CHAR(13)+ ' ,'''+@INSWEIGHT+''''           
SELECT @QRY=@QRY+CHAR(13)+ ' )'                                    
PRINT @QRY                                    
EXEC (@QRY)          
DECLARE @COUNT INT   SELECT @COUNT = COUNT(*) FROM PERSONALINFO WHERE PERSONALID = @ROWID   IF @COUNT = 0   BEGIN   SELECT 'RECORD NOT FOUND IN PERSONALINFO' AS ROWID      END   ELSE   BEGIN  SELECT @ROWID AS ROWID      END        
END 



",
@"

CREATE PROCEDURE [DBO].[GET_LEDGER_DET]        
@GROUPCODE VARCHAR(10),        
@REGNO VARCHAR(10)        
AS        
BEGIN        
SET NOCOUNT ON;        
CREATE TABLE #TEMPLEDGER (        
INSTALLMENT INT,        
AMOUNT DECIMAL(18,2),        
WEIGHT DECIMAL(18,3),        
RECEIPTNO VARCHAR(50),        
RDATE VARCHAR(10),        
RATE DECIMAL(18,2),        
TOTAMOUNT DECIMAL(18,2),        
TOTWEIGHT DECIMAL(18,3),        
MODEPAY VARCHAR(10),        
BONUS DECIMAL(18,2)        
);        
DECLARE @FIRSTRDATE DATE;        
DECLARE @INSTALLMENT INT;        
DECLARE @AMOUNT DECIMAL(18,2);        
DECLARE @WEIGHT DECIMAL(18,3);        
DECLARE @RECEIPTNO VARCHAR(50);        
DECLARE @RDATE DATE;        
DECLARE @RATE DECIMAL(18,2);        
DECLARE @TOTAMOUNT DECIMAL(18,2);        
DECLARE @TOTWEIGHT DECIMAL(18,3);        
DECLARE @MODEPAY VARCHAR(10);        
DECLARE @BONUSPERCENTAGE DECIMAL(5,2);        
DECLARE @BONUSAMOUNT DECIMAL(18,2);        
DECLARE @DAYSDIFFERENCE INT;        
SELECT TOP 1 @FIRSTRDATE = CAST(RDATE AS DATE)        
FROM SCHEMETRAN        
WHERE GROUPCODE = @GROUPCODE AND REGNO = @REGNO        
ORDER BY RDATE;        
DECLARE CURINSTALLMENTS CURSOR FOR        
SELECT         
INSTALLMENT,        
AMOUNT,        
WEIGHT,        
RECEIPTNO,        
CAST(RDATE AS DATE),        
RATE,        
(SELECT SUM(AMOUNT) FROM SCHEMETRAN WHERE GROUPCODE = ST.GROUPCODE AND REGNO = ST.REGNO AND INSTALLMENT <= ST.INSTALLMENT),        
(SELECT SUM(WEIGHT) FROM SCHEMETRAN WHERE GROUPCODE = ST.GROUPCODE AND REGNO = ST.REGNO AND INSTALLMENT <= ST.INSTALLMENT),        
CASE         
WHEN ISNULL(ST.ACCODE, '') IN ('ONLINE', 'WEB', 'NETPAY') THEN 'ONLINE'        
WHEN ISNULL(ST.ACCODE, '') = 'APP' THEN 'APP'        
WHEN ISNULL(ST.ACCODE, '') = '' AND MODEPAY = 'R' THEN 'ONLINE'        
ELSE 'DIRECT'        
END        
FROM SCHEMETRAN ST        
WHERE ST.GROUPCODE = @GROUPCODE AND ST.REGNO = @REGNO AND ST.CANCEL <> 'Y'        
ORDER BY ST.INSTALLMENT;        
OPEN CURINSTALLMENTS;        
FETCH NEXT FROM CURINSTALLMENTS INTO @INSTALLMENT, @AMOUNT, @WEIGHT, @RECEIPTNO, @RDATE, @RATE, @TOTAMOUNT, @TOTWEIGHT, @MODEPAY;        
WHILE @@FETCH_STATUS = 0        
BEGIN        
SET @DAYSDIFFERENCE = DATEDIFF(DAY, @FIRSTRDATE, @RDATE);        
SET @BONUSPERCENTAGE =         
CASE         
WHEN @DAYSDIFFERENCE = 0 THEN 5        
WHEN @DAYSDIFFERENCE <= 75 THEN 5        
WHEN @DAYSDIFFERENCE BETWEEN 76 AND 150 THEN 3.75        
WHEN @DAYSDIFFERENCE BETWEEN 151 AND 225 THEN 2        
WHEN @DAYSDIFFERENCE BETWEEN 226 AND 300 THEN 0.75        
ELSE 0        
END;        
SET @BONUSAMOUNT = @AMOUNT * (@BONUSPERCENTAGE / 100);        
INSERT INTO #TEMPLEDGER (INSTALLMENT, AMOUNT, WEIGHT, RECEIPTNO, RDATE, RATE, TOTAMOUNT, TOTWEIGHT, MODEPAY, BONUS)        
VALUES (@INSTALLMENT, @AMOUNT, @WEIGHT, @RECEIPTNO, CONVERT(VARCHAR, @RDATE, 3), @RATE, @TOTAMOUNT, @TOTWEIGHT, @MODEPAY, @BONUSAMOUNT);        
FETCH NEXT FROM CURINSTALLMENTS INTO @INSTALLMENT, @AMOUNT, @WEIGHT, @RECEIPTNO, @RDATE, @RATE, @TOTAMOUNT, @TOTWEIGHT, @MODEPAY;        
END;        
CLOSE CURINSTALLMENTS;        
DEALLOCATE CURINSTALLMENTS;        
SELECT * FROM #TEMPLEDGER ORDER BY INSTALLMENT;        
DROP TABLE #TEMPLEDGER;        
END    

",
@"


CREATE PROCEDURE [dbo].[JOINSCHEME_GETSCHEMES]                  
AS                  
BEGIN                  
SELECT S.FIXEDINS,S.SCHEMEID,S.SCHEMENAME,S.INSTALMENT,S.WEIGHTLEDGER                   
,S.MAXINSPERMONTH,S.METALTYPE,S.GIFTMININS,S.FREEINS                   
,S.FREEINSNO,S.FREEINSCODE,S.SCHEMETYPE,S.MAXAMTPERINS,S.MULTIPLEAMT,S.VARIABLEINS,M.IMAGE IMAGES,M.DESCRIPTION  FROM SCHEME AS S             
INNER JOIN           
SCHEMEIMAGES AS M  on           
S.SCHEMEID= M.SCHEMEID          
WHERE ISNULL(ADDNEWMEMBER,'') = 'Y'                  
END     



",
@"


CREATE PROCEDURE [DBO].[GET_BONUS_DET]                  
@GROUPCODE VARCHAR(10),                  
@REGNO VARCHAR(10)                  
AS                  
BEGIN                  
DECLARE @BONUSAMOUNTTOTAL DECIMAL(10,2) = 0;            
DECLARE @DAYSDIFFERENCE INT;            
DECLARE @BONUSPERCENTAGE DECIMAL(5,2);            
DECLARE @AMOUNT DECIMAL(10,2);            
DECLARE @BONUSAMOUNT DECIMAL(10,2);            
DECLARE @FIRSTRDATE DATE;            
              
DECLARE CURINSTALLMENTS CURSOR FOR            
SELECT RDATE, AMOUNT            
FROM SCHEMETRAN             
WHERE GROUPCODE = @GROUPCODE AND REGNO = @REGNO           
ORDER BY RDATE          
          
OPEN CURINSTALLMENTS          
          
DECLARE @RDATE DATE          
FETCH NEXT FROM CURINSTALLMENTS INTO @RDATE, @AMOUNT         
                   
SET @FIRSTRDATE = GETDATE();          
          
WHILE @@FETCH_STATUS = 0            
BEGIN            
                  
                  
SELECT @DAYSDIFFERENCE = DATEDIFF(DAY, @RDATE, @FIRSTRDATE);            
                     
IF @DAYSDIFFERENCE = 0        
SET @BONUSPERCENTAGE = 5;        
ELSE IF @DAYSDIFFERENCE <= 75              
SET @BONUSPERCENTAGE = 5;              
ELSE IF @DAYSDIFFERENCE BETWEEN 76 AND 150               
SET @BONUSPERCENTAGE = 3.75;              
ELSE IF @DAYSDIFFERENCE BETWEEN 151 AND 225               
SET @BONUSPERCENTAGE = 2;              
ELSE IF @DAYSDIFFERENCE BETWEEN 226 AND 300               
SET @BONUSPERCENTAGE = 0.75;              
ELSE               
SET @BONUSPERCENTAGE = 0;        
        
                   
SET @BONUSAMOUNT = @AMOUNT * (@BONUSPERCENTAGE / 100);             
                     
  
PRINT @BONUSAMOUNT;          
PRINT @DAYSDIFFERENCE;          
PRINT @BONUSPERCENTAGE          
PRINT @FIRSTRDATE          
          
SET @BONUSAMOUNTTOTAL += @BONUSAMOUNT;            
                  
FETCH NEXT FROM CURINSTALLMENTS INTO @RDATE, @AMOUNT;            
END            
          
CLOSE CURINSTALLMENTS;            
DEALLOCATE CURINSTALLMENTS;            
                
SELECT @BONUSAMOUNTTOTAL AS RESULT;            
END 


",
@"

    
CREATE PROCEDURE [DBO].[GET_BONUSWT_DET]                        
@GROUPCODE VARCHAR(10),                        
@REGNO VARCHAR(10)                        
AS                        
BEGIN                        
DECLARE @BONUSWEIGHTTOTAL DECIMAL(10,6) = 0;                  
DECLARE @DAYSDIFFERENCE INT;                  
DECLARE @BONUSPERCENTAGE DECIMAL(5,2);                  
DECLARE @WEIGHT DECIMAL(10,2);                  
DECLARE @BONUSWEIGHT DECIMAL(10,5);                  
DECLARE @FIRSTRDATE DATE;                  
                    
DECLARE CURINSTALLMENTS CURSOR FOR                  
SELECT RDATE, WEIGHT                  
FROM SCHEMETRAN                   
WHERE GROUPCODE = @GROUPCODE AND REGNO = @REGNO                 
ORDER BY RDATE;                  
                
OPEN CURINSTALLMENTS;                  
                
DECLARE @RDATE DATE;                  
FETCH NEXT FROM CURINSTALLMENTS INTO @RDATE, @WEIGHT;                  
                    
-- FETCH THE FIRST RDATE VALUE                
SET @FIRSTRDATE = GETDATE();                
                
WHILE @@FETCH_STATUS = 0                  
BEGIN                  
                        
                        
SELECT @DAYSDIFFERENCE = DATEDIFF(DAY, @RDATE, @FIRSTRDATE);                  
                        
-- CALCULATE THE BONUS PERCENTAGE BASED ON THE DAYS DIFFERENCE                
IF @DAYSDIFFERENCE = 0        
SET @BONUSPERCENTAGE = 5;        
ELSE IF @DAYSDIFFERENCE <= 75              
SET @BONUSPERCENTAGE = 5;              
ELSE IF @DAYSDIFFERENCE BETWEEN 76 AND 150               
SET @BONUSPERCENTAGE = 3.75;              
ELSE IF @DAYSDIFFERENCE BETWEEN 151 AND 225               
SET @BONUSPERCENTAGE = 2;              
ELSE IF @DAYSDIFFERENCE BETWEEN 226 AND 300               
SET @BONUSPERCENTAGE = 0.75;              
ELSE               
SET @BONUSPERCENTAGE = 0;        
                 
                        
-- CALCULATE THE BONUS AMOUNT                
SET @BONUSWEIGHT = @WEIGHT * (@BONUSPERCENTAGE / 100);                   
                        
-- OUTPUT THE BONUS AMOUNT FOR DEBUGGING (OPTIONAL)                
PRINT @BONUSWEIGHT;                
PRINT @DAYSDIFFERENCE;                
PRINT @BONUSPERCENTAGE                
PRINT @FIRSTRDATE                
                
-- ACCUMULATE THE TOTAL BONUS AMOUNT                
SET @BONUSWEIGHTTOTAL += @BONUSWEIGHT;                  
                        
FETCH NEXT FROM CURINSTALLMENTS INTO @RDATE, @WEIGHT;                  
END                  
                
CLOSE CURINSTALLMENTS;                  
DEALLOCATE CURINSTALLMENTS;                  
                
-- OUTPUT THE TOTAL BONUS AMOUNT                  
SELECT @BONUSWEIGHTTOTAL AS RESULT;                  
END 

",
@"

CREATE PROCEDURE [DBO].[GET_DIGI_DATA]              
@GROUPCODE VARCHAR(15),                 
@REGNO INT                          
AS              
BEGIN              
DECLARE @SCHEMEID VARCHAR(255)              
DECLARE @JOINDATE VARCHAR(255)     
DECLARE @INSTALMENT VARCHAR(255)     
DECLARE @TOTWEIGHT VARCHAR(255)     
DECLARE @CNT INT              
DECLARE @MATURITY VARCHAR(255)             
DECLARE @MINAMT INT           
DECLARE @TOTAMT INT           
DECLARE @REMAMT INT           
SELECT @SCHEMEID = CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'DIGI_SCHEMEID'            
SELECT @MINAMT = CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'DIGI_MINAMT'           
SELECT @INSTALMENT = INSTALMENT FROM SCHEME WHERE SCHEMEID = @SCHEMEID              
SELECT @CNT = COUNT(*) FROM SCHEMETRAN A LEFT JOIN SCHEMEMAST B ON A.GROUPCODE=B.GROUPCODE               
AND A.REGNO=B.REGNO WHERE A.GROUPCODE = ''+@GROUPCODE+'' AND A.REGNO = ''+@REGNO+'' AND B.SCHEMEID=@SCHEMEID        
SELECT TOP 1 @JOINDATE=JOINDATE FROM SCHEMEMAST WHERE GROUPCODE=''+@GROUPCODE+'' AND REGNO = ''+@REGNO+''    
SELECT @TOTWEIGHT=SUM(WEIGHT) FROM SCHEMETRAN A WHERE A.GROUPCODE = ''+@GROUPCODE+'' AND A.REGNO = ''+@REGNO+''    
SELECT @MATURITY = DATEDIFF(DAY, @JOINDATE, GETDATE())    
SELECT @TOTAMT = SUM(AMOUNT) FROM SCHEMETRAN A LEFT JOIN SCHEMEMAST B ON A.GROUPCODE=B.GROUPCODE               
AND A.REGNO=B.REGNO WHERE A.GROUPCODE = ''+@GROUPCODE+'' AND A.REGNO = ''+@REGNO+'' AND B.SCHEMEID=@SCHEMEID             
--SELECT @REMAMT=(@MINAMT-@TOTAMT)          
--SELECT @TOTAMT =7000          
SELECT @REMAMT=(@MINAMT-@TOTAMT)          
SELECT @INSTALMENT AS INSTALMENT,@CNT AS PAIDINSCOUNT,@MATURITY AS MATURITY_DAYS,          
@MINAMT AS MINIMUM_AMOUNT, @TOTAMT AS TOTAL_AMOUNT,  @REMAMT AS REMAINING_AMOUNT ,@TOTWEIGHT as TOTAL_WEIGHT                                                      
END 

",
@"

CREATE PROCEDURE [dbo].[GET_LEDGER_SUM]                
@MOBILENO VARCHAR(15)                
AS                
BEGIN                
SELECT M.COSTID COSTID,SCHEMENAME SCHEMENAME,M.SCHEMEID,M.GROUPCODE,M.REGNO,PNAME,MOBILENO,S.METALTYPE,M.JOINDATE,S.INSBY,S.DUEDAYS               
,(SELECT TOP 1 AMOUNT FROM SCHEMETRAN WHERE GROUPCODE=M.GROUPCODE AND REGNO=M.REGNO AND INSTALLMENT = 1)INSAMOUNT                
,MAX(INSTALLMENT)PAINDINS,INSTALMENT NOOFINS                
,SUM(T.AMOUNT)AMOUNT,SUM(T.WEIGHT)WEIGHT                
,WEIGHTLEDGER,MAXINSPERMONTH                
,(SELECT COUNT(*) FROM SCHEMETRAN WHERE GROUPCODE=M.GROUPCODE AND REGNO=M.REGNO AND ISNULL(CANCEL,'')='' AND MONTH(RDATE)=MONTH(GETDATE()))PAIDINSMONTH                
FROM SCHEMEMAST AS M                 
INNER JOIN SCHEME AS S ON S.SCHEMEID=M.SCHEMEID                
INNER JOIN SCHEMETRAN AS T ON T.GROUPCODE=M.GROUPCODE AND T.REGNO=M.REGNO AND ISNULL(CANCEL,'')=''                
WHERE UMOBILENO = @MOBILENO AND M.ACTIVE='Y'  AND ISNULL(M.DOCLOSE,'')=''              
GROUP BY M.GROUPCODE,M.REGNO,PNAME,MOBILENO,S.METALTYPE,M.SCHEMEID,SCHEMENAME,M.JOINDATE,INSTALMENT,WEIGHTLEDGER,MAXINSPERMONTH,M.COSTID ,S.INSBY,S.DUEDAYS            
END  

",


};


                if (G_Obj.Cn.State != ConnectionState.Open)
                    G_Obj.Cn.Open();

                using (SqlCommand command = new SqlCommand(dropProcedureCommand, G_Obj.Cn))
                {
                    command.ExecuteNonQuery();
                }

                using (SqlTransaction transaction = G_Obj.Cn.BeginTransaction())
                {
                    try
                    {
                        foreach (var spCommand in spCommands)
                        {
                            using (SqlCommand cmd = new SqlCommand(spCommand, G_Obj.Cn, transaction))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return Ok("All stored procedures executed successfully.");
                    }
                    catch (Exception Ex)
                    {
                        transaction.Rollback();
                        return Content(System.Net.HttpStatusCode.BadRequest, Ex.InnerException.Message);
                    }
                }
            }
            catch (Exception Ex)
            {
                return Content(System.Net.HttpStatusCode.BadRequest, Ex.InnerException.Message);
            }
        }
        #endregion
    }
}