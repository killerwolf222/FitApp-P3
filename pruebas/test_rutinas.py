import os
import uuid
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC


def iniciar_sesion(navegador):
    navegador.find_element(By.ID, "email").send_keys(
        os.environ["FITAPP_TEST_USER"]
    )

    navegador.find_element(By.ID, "password").send_keys(
        os.environ["FITAPP_TEST_PASSWORD"]
    )

    navegador.find_element(By.CSS_SELECTOR, ".login-btn").click()

    WebDriverWait(navegador, 15).until(
        EC.url_contains("panel.html")
    )


def esperar_alerta(navegador):
    WebDriverWait(navegador, 15).until(
        EC.invisibility_of_element_located(
            (By.CSS_SELECTOR, ".swal2-container")
        )
    )


def crear_rutina(navegador):
    espera = WebDriverWait(navegador, 15)
    nombre = "Rutina_Test_" + uuid.uuid4().hex[:6]

    navegador.find_element(
        By.CSS_SELECTOR, "button[onclick=\"showTab('create')\"]"
    ).click()

    navegador.find_element(By.ID, "routineName").send_keys(nombre)
    navegador.find_element(By.ID, "exerciseName").send_keys("Press de banca")

    peso = navegador.find_element(By.ID, "exerciseWeight")
    peso.clear()
    peso.send_keys("40")

    navegador.find_element(
        By.CSS_SELECTOR, "button[onclick='addExercise()']"
    ).click()

    esperar_alerta(navegador)

    espera.until(
        EC.element_to_be_clickable(
            (By.CSS_SELECTOR, "button[onclick='saveRoutine()']")
        )
    ).click()

    espera.until(
        EC.text_to_be_present_in_element(
            (By.ID, "swal2-title"), "Rutina guardada"
        )
    )

    navegador.find_element(By.CSS_SELECTOR, ".swal2-confirm").click()
    esperar_alerta(navegador)

    return nombre


def consultar_rutinas(navegador):
    navegador.find_element(
        By.CSS_SELECTOR, "button[onclick=\"showTab('routines')\"]"
    ).click()


def buscar_rutina(navegador, nombre):
    return WebDriverWait(navegador, 15).until(
        EC.visibility_of_element_located(
            (By.XPATH, f"//div[@class='routine-card'][.//h3[text()='{nombre}']]")
        )
    )


# CP-05 - Crear rutina
def test_crear_rutina(navegador):
    iniciar_sesion(navegador)
    nombre = crear_rutina(navegador)

    navegador.refresh()
    consultar_rutinas(navegador)

    rutina = buscar_rutina(navegador, nombre)

    assert nombre in rutina.text


# CP-06 - Consultar rutina
def test_consultar_rutinas(navegador):
    iniciar_sesion(navegador)
    nombre = crear_rutina(navegador)

    navegador.refresh()
    consultar_rutinas(navegador)

    rutina = buscar_rutina(navegador, nombre)

    assert nombre in rutina.text
    assert "Press de banca" in rutina.text


# CP-07 - Eliminar rutina
def test_eliminar_rutina(navegador):
    iniciar_sesion(navegador)
    nombre = crear_rutina(navegador)

    consultar_rutinas(navegador)

    rutina = buscar_rutina(navegador, nombre)

    rutina.find_element(By.CSS_SELECTOR, ".delete-btn").click()

    espera = WebDriverWait(navegador, 15)

    espera.until(
        EC.element_to_be_clickable(
            (By.CSS_SELECTOR, ".swal2-confirm")
        )
    ).click()

    espera.until(
        EC.text_to_be_present_in_element(
            (By.ID, "swal2-title"), "Rutina eliminada"
        )
    )

    navegador.find_element(By.CSS_SELECTOR, ".swal2-confirm").click()
    esperar_alerta(navegador)

    navegador.refresh()
    consultar_rutinas(navegador)

    espera.until(
        lambda driver: "Cargando rutinas..." not in
        driver.find_element(By.ID, "routinesContainer").text
    )

    listado = navegador.find_element(By.ID, "routinesContainer").text

    assert "Error cargando rutinas" not in listado
    assert nombre not in listado