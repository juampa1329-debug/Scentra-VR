import smtplib
from email.mime.text import MIMEText

# Oracle Email Delivery
SMTP_HOST = "smtp.email.us-ashburn-1.oci.oraclecloud.com"
SMTP_PORT = 587

# Credenciales SMTP generadas por Oracle
SMTP_USER = "ocid1.user.oc1..aaaaaaaazc24p76bpulqvjsr6uwrxsjacmbbdvplxqifnspqmjylngzibhlq@ocid1.tenancy.oc1..aaaaaaaawiolkxegbhnlalhlbveuodvvl3uiv5ji33iv6k6kbk5hwkkik3uq.qy.com"
SMTP_PASS = "IH$>l)7:5Fa.ELdtx{+_"

# Correo autorizado en Approved Senders
FROM_EMAIL = "info@scentra-ai.online"

# Correo donde quieres recibir la prueba
DESTINO = "juampa1329@gmail.com"

msg = MIMEText("""
Prueba de Oracle Email Delivery.

Si recibes este correo, la configuración SMTP está funcionando correctamente.
""")

msg["Subject"] = "Prueba SMTP Oracle Cloud"
msg["From"] = FROM_EMAIL
msg["To"] = DESTINO

try:
    server = smtplib.SMTP(SMTP_HOST, SMTP_PORT)
    server.set_debuglevel(1)

    server.ehlo()
    server.starttls()
    server.ehlo()

    print("Conectado al servidor SMTP")
    print("Intentando autenticación...")

    server.login(SMTP_USER.strip(), SMTP_PASS.strip())

    print("Autenticación exitosa")

    server.send_message(msg)

    print("Correo enviado correctamente")

    server.quit()

except Exception as e:
    print("ERROR:")
    print(e)