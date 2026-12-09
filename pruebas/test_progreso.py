from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC

from test_rutinas import (
    iniciar_sesion,
    crear_rutina,
    consultar_rutinas,
    buscar_rutina
)


def registrar_progreso(navegador):
    iniciar_sesion(navegador)
    nombre = crear_rutina(navegador)

    consultar_rutinas(navegador)
    rutina = buscar_rutina(navegador, nombre)

    rutina.find_element(By.CSS_SELECTOR, ".progress-btn").click()

    espera = WebDriverWait(navegador, 15)

    espera.until(
        EC.visibility_of_element_located((By.ID, "progressModal"))
    )

    navegador.find_element(By.ID, "modalWeight").send_keys("80")
    navegador.find_element(By.ID, "modalNotes").send_keys("Prueba Selenium")

    navegador.find_element(
        By.CSS_SELECTOR, "button[onclick='saveProgress()']"
    ).click()

    alerta = espera.until(EC.alert_is_present())

    mensaje = alerta.text
    alerta.accept()

    return mensaje


# CP-11 - Registrar progreso
def test_registrar_progreso(navegador):
    mensaje = registrar_progreso(navegador)

    assert "Progreso guardado correctamente" in mensaje


# CP-12 - Consultar progreso
def test_consultar_progreso(navegador):
    mensaje = registrar_progreso(navegador)

    assert "Progreso guardado correctamente" in mensaje

    navegador.refresh()

    navegador.find_element(
        By.CSS_SELECTOR, "button[onclick=\"showTab('dashboard')\"]"
    ).click()

    espera = WebDriverWait(navegador, 15)

    espera.until(
        lambda driver: float(
            driver.find_element(
                By.ID, "maxWeightDisplay"
            ).text.replace("kg", "")
        ) >= 80 if driver.find_element(
            By.ID, "maxWeightDisplay"
        ).text.endswith("kg") else False
    )

    peso = navegador.find_element(By.ID, "maxWeightDisplay").text
    entrenamientos = navegador.find_element(By.ID, "totalWorkouts").text

    assert float(peso.replace("kg", "")) >= 80
    assert int(entrenamientos) > 0

    assert navegador.find_element(
        By.ID, "progressChart"
    ).is_displayed()