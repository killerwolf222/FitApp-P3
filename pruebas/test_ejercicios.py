from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC

from test_rutinas import (
    iniciar_sesion,
    crear_rutina,
    consultar_rutinas,
    buscar_rutina,
    esperar_alerta
)


def abrir_crear_rutina(navegador):
    iniciar_sesion(navegador)

    navegador.find_element(
        By.CSS_SELECTOR, "button[onclick=\"showTab('create')\"]"
    ).click()


def agregar_ejercicio(navegador, nombre):
    navegador.find_element(By.ID, "exerciseName").send_keys(nombre)

    navegador.find_element(
        By.CSS_SELECTOR, "button[onclick='addExercise()']"
    ).click()

    esperar_alerta(navegador)


# CP-08 - Agregar ejercicio
def test_agregar_ejercicio(navegador):
    abrir_crear_rutina(navegador)
    agregar_ejercicio(navegador, "Sentadillas")

    listado = navegador.find_element(By.ID, "exerciseItems")

    assert "Sentadillas" in listado.text


# CP-09 - Consultar ejercicios
def test_consultar_ejercicios(navegador):
    iniciar_sesion(navegador)
    nombre = crear_rutina(navegador)

    navegador.refresh()
    consultar_rutinas(navegador)

    rutina = buscar_rutina(navegador, nombre)

    assert "Press de banca" in rutina.text
    assert "3 series" in rutina.text
    assert "10 reps" in rutina.text
    assert "40kg" in rutina.text


# CP-10 - Eliminar ejercicio
def test_eliminar_ejercicio(navegador):
    abrir_crear_rutina(navegador)

    agregar_ejercicio(navegador, "Sentadillas")
    agregar_ejercicio(navegador, "Abdominales")

    ejercicio = navegador.find_element(
        By.XPATH,
        "//div[@class='exercise-item'][.//span[text()='Sentadillas']]"
    )

    ejercicio.find_element(
        By.CSS_SELECTOR, ".remove-exercise-btn"
    ).click()

    listado = navegador.find_element(By.ID, "exerciseItems")

    assert "Sentadillas" not in listado.text
    assert "Abdominales" in listado.text