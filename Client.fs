module Client

open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom

let main() =
    // Kiválasztjuk a gombot és a <p> elemet
    let btn = document.getElementById("btn")
    let output = document.getElementById("output")

    // Ha a gomb létezik, hozzárendelünk egy onclick eseményt
    if not (isNull btn) && not (isNull output) then
        btn.onclick <- fun _ ->
            output.innerText <- "Hello F# SPA világ a gombnyomásra!  vagy nem?"